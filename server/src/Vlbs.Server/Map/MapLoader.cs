using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace Vlbs.Server.Map
{
    public static class MapLoader
    {
        public const string Magic = "BSMAP001";
        public const int HeaderSize = 128;
        public const uint FormatVersion = 1;
        public const string GameVersion = "6.1.4";

        private static readonly byte[] ExpectedMagic = Encoding.ASCII.GetBytes(Magic);
        private static readonly byte[] ExpectedGameVersion = BuildGameVersionBytes();
        private static readonly Dictionary<string, bool> KnownSections = BuildKnownSections();

        public static MapDocument Load(string path)
        {
            return Load(path, null);
        }

        public static MapDocument Load(string path, MapManifestEntry expected)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь к файлу карты", nameof(path));
            }
            byte[] file = ReadAllBytes(path);
            MapDocument document = Parse(file, path);
            if (expected != null)
            {
                VerifyManifest(document, file, path, expected);
            }
            return document;
        }

        public static MapDocument Parse(byte[] file, string sourcePath)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }
            if (file.Length < HeaderSize)
            {
                throw new MapFormatException(
                    "файл короче заголовка BSMAP001: " + file.Length + " байт", sourcePath, file.Length);
            }
            Header header = ReadHeader(file, sourcePath);
            byte[] payload = DecompressPayload(file, header, sourcePath);
            VerifyPayloadHash(payload, header.PayloadSha256, sourcePath);

            MapDocument document = new MapDocument();
            document.SourcePath = sourcePath ?? string.Empty;
            document.FormatVersion = header.FormatVersion;
            document.GameVersion = GameVersion;
            document.Flags = header.Flags;
            document.SceneSha256 = header.SceneSha256;
            document.PayloadSha256 = header.PayloadSha256;

            Dictionary<string, MapSection> sections = ReadSectionTable(payload, sourcePath);
            string[] strings = MapSectionDecoder.ReadStrings(payload, sections["STR "], sourcePath);
            MapSectionDecoder.Decode(document, payload, strings, sections, sourcePath);
            MapValidator.Validate(document);
            return document;
        }

        private static Header ReadHeader(byte[] file, string path)
        {
            for (int i = 0; i < ExpectedMagic.Length; i++)
            {
                if (file[i] != ExpectedMagic[i])
                {
                    throw new MapFormatException("неверная сигнатура файла (ожидался magic BSMAP001)", path, 0);
                }
            }
            Header header = new Header();
            header.FormatVersion = BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(8, 4));
            if (header.FormatVersion != FormatVersion)
            {
                throw new MapFormatException(
                    "неподдерживаемая версия формата: " + header.FormatVersion, path, 8);
            }
            ReadOnlySpan<byte> versionBytes = file.AsSpan(12, 8);
            if (!versionBytes.SequenceEqual(ExpectedGameVersion))
            {
                throw new MapFormatException(
                    "заголовок не для версии игры " + GameVersion, path, 12);
            }
            header.Flags = BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(20, 4));
            if ((header.Flags & 1u) == 0 || (header.Flags & ~1u) != 0)
            {
                throw new MapFormatException(
                    "неподдерживаемые флаги заголовка: 0x" + header.Flags.ToString("X8"), path, 20);
            }
            header.UncompressedSize = BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(24, 4));
            header.CompressedSize = BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(28, 4));
            header.FileSize = BinaryPrimitives.ReadUInt64LittleEndian(file.AsSpan(32, 8));
            if (header.FileSize != (ulong)file.Length)
            {
                throw new MapFormatException(
                    "fileSize в заголовке " + header.FileSize + " не совпадает с размером файла " + file.Length,
                    path, 32);
            }
            if (header.UncompressedSize == 0 || header.UncompressedSize > (uint)MapLimits.MaxPayloadBytes)
            {
                throw new MapFormatException(
                    "недопустимый размер распакованного payload: " + header.UncompressedSize, path, 24);
            }
            if (header.CompressedSize != (uint)(file.Length - HeaderSize)
                || header.CompressedSize == 0 || header.CompressedSize > MapLimits.MaxFileBytes)
            {
                throw new MapFormatException(
                    "недопустимый размер сжатого payload: " + header.CompressedSize, path, 28);
            }
            for (int i = 104; i < HeaderSize; i++)
            {
                if (file[i] != 0)
                {
                    throw new MapFormatException("reserved-байты заголовка должны быть нулевыми", path, i);
                }
            }
            header.SceneSha256 = file.AsSpan(40, 32).ToArray();
            header.PayloadSha256 = file.AsSpan(72, 32).ToArray();
            return header;
        }

        private static byte[] DecompressPayload(byte[] file, Header header, string path)
        {
            byte[] payload = new byte[header.UncompressedSize];
            try
            {
                using (MemoryStream source = new MemoryStream(file, HeaderSize, (int)header.CompressedSize, false))
                using (DeflateStream inflater = new DeflateStream(source, CompressionMode.Decompress))
                {
                    int total = 0;
                    while (total < payload.Length)
                    {
                        int read = inflater.Read(payload, total, payload.Length - total);
                        if (read <= 0)
                        {
                            break;
                        }
                        total += read;
                    }
                    if (total != payload.Length)
                    {
                        throw new MapFormatException(
                            "payload распакован не полностью: " + total + " из " + payload.Length + " байт",
                            path, HeaderSize);
                    }
                    if (inflater.ReadByte() >= 0)
                    {
                        throw new MapFormatException(
                            "в сжатом payload лишние данные сверх объявленного размера", path, HeaderSize);
                    }
                }
            }
            catch (InvalidDataException error)
            {
                throw new MapFormatException(
                    "не удалось распаковать payload (DEFLATE): " + error.Message, path, HeaderSize);
            }
            return payload;
        }

        private static void VerifyPayloadHash(byte[] payload, byte[] expectedHash, string path)
        {
            byte[] actual = SHA256.HashData(payload);
            if (!actual.AsSpan().SequenceEqual(expectedHash))
            {
                throw new MapFormatException(
                    "payloadSha256 не совпадает: файл повреждён или подменён", path, 72);
            }
        }

        private static Dictionary<string, MapSection> ReadSectionTable(byte[] payload, string path)
        {
            MapBinaryReader reader = new MapBinaryReader(payload, 0, payload.Length, path);
            uint sectionCount = reader.ReadUInt32();
            if (sectionCount == 0 || sectionCount > MapLimits.MaxSections)
            {
                throw reader.Error("недопустимое число секций payload: " + sectionCount);
            }
            long tableEnd = 4L + (long)sectionCount * 24L;
            if (tableEnd > payload.Length)
            {
                throw reader.Error("таблица секций выходит за границы payload");
            }
            MapSection[] entries = new MapSection[sectionCount];
            Dictionary<string, MapSection> byTag = new Dictionary<string, MapSection>(StringComparer.Ordinal);
            for (int i = 0; i < sectionCount; i++)
            {
                string tag = Encoding.ASCII.GetString(reader.ReadBytes(4));
                uint version = reader.ReadUInt32();
                ulong offset = reader.ReadUInt64();
                ulong length = reader.ReadUInt64();
                bool known = KnownSections.ContainsKey(tag);
                if (known && version != 1)
                {
                    throw reader.Error("неподдерживаемая версия секции " + tag + ": " + version);
                }
                if ((offset & 7UL) != 0)
                {
                    throw reader.Error("секция " + tag + " не выровнена на 8 байт");
                }
                if (offset < (ulong)tableEnd || offset > (ulong)payload.Length
                    || length > (ulong)payload.Length - offset)
                {
                    throw reader.Error("секция " + tag + " выходит за границы payload");
                }
                MapSection entry = new MapSection();
                entry.Tag = tag;
                entry.Version = version;
                entry.Offset = (int)offset;
                entry.Length = (int)length;
                entries[i] = entry;
                if (known && !byTag.TryAdd(tag, entry))
                {
                    throw reader.Error("секция " + tag + " повторяется");
                }
            }
            MapSection[] sorted = (MapSection[])entries.Clone();
            Array.Sort(sorted, (left, right) => left.Offset.CompareTo(right.Offset));
            long previousEnd = tableEnd;
            for (int i = 0; i < sorted.Length; i++)
            {
                if (sorted[i].Offset < previousEnd)
                {
                    throw reader.Error("секции payload пересекаются: " + sorted[i].Tag);
                }
                previousEnd = (long)sorted[i].Offset + sorted[i].Length;
            }
            foreach (KeyValuePair<string, bool> pair in KnownSections)
            {
                if (pair.Value && !byTag.ContainsKey(pair.Key))
                {
                    throw new MapFormatException("в payload нет обязательной секции '" + pair.Key + "'", path, 0);
                }
            }
            return byTag;
        }

        private static void VerifyManifest(
            MapDocument document, byte[] file, string path, MapManifestEntry expected)
        {
            if (!string.IsNullOrEmpty(expected.Name) && document.Meta.SceneName != expected.Name)
            {
                throw new MapFormatException(
                    "имя сцены в META '" + document.Meta.SceneName + "' не совпадает с манифестом '"
                    + expected.Name + "'", path, 0);
            }
            if (expected.SizeBytes > 0 && expected.SizeBytes != file.Length)
            {
                throw new MapFormatException(
                    "размер файла " + file.Length + " не совпадает с манифестом " + expected.SizeBytes, path, 0);
            }
            VerifyHash("fileSha256", expected.FileSha256, SHA256.HashData(file), path, 0);
            VerifyHash("sceneSha256", expected.SceneSha256, document.SceneSha256, path, 40);
            VerifyHash("payloadSha256", expected.PayloadSha256, document.PayloadSha256, path, 72);
            if (expected.Counts != null)
            {
                string mismatch = expected.Counts.FindMismatch(document.Statistics);
                if (mismatch != null)
                {
                    throw new MapFormatException(
                        "счётчики карты " + expected.Id + " не совпадают с manifest.json: " + mismatch, path, 0);
                }
            }
        }

        private static void VerifyHash(
            string field, string expectedHex, byte[] actualBytes, string path, long offset)
        {
            if (string.IsNullOrWhiteSpace(expectedHex))
            {
                throw new MapFormatException("в manifest.json не указан " + field, path, offset);
            }
            string actualHex = Convert.ToHexStringLower(actualBytes);
            if (!string.Equals(expectedHex, actualHex, StringComparison.OrdinalIgnoreCase))
            {
                throw new MapFormatException(
                    field + " не совпадает с manifest.json: файл повреждён или устарел", path, offset);
            }
        }

        private static byte[] ReadAllBytes(string path)
        {
            try
            {
                FileInfo info = new FileInfo(path);
                if (!info.Exists)
                {
                    throw new MapFormatException("файл карты не найден", path);
                }
                if (info.Length > MapLimits.MaxFileBytes)
                {
                    throw new MapFormatException(
                        "файл карты больше лимита " + MapLimits.MaxFileBytes + " байт: " + info.Length, path, 0);
                }
                return File.ReadAllBytes(path);
            }
            catch (IOException error)
            {
                if (error is MapFormatException)
                {
                    throw;
                }
                throw new MapFormatException("не удалось прочитать файл карты: " + error.Message, path);
            }
            catch (UnauthorizedAccessException error)
            {
                throw new MapFormatException("нет доступа к файлу карты: " + error.Message, path);
            }
        }

        private static byte[] BuildGameVersionBytes()
        {
            byte[] bytes = new byte[8];
            Encoding.ASCII.GetBytes(GameVersion, 0, GameVersion.Length, bytes, 0);
            return bytes;
        }

        private static Dictionary<string, bool> BuildKnownSections()
        {
            string[] required =
            {
                "STR ", "HIER", "BOX ", "MESH", "MPOO", "RB  ", "SCRP", "MODE", "SPWN", "EVNT", "META"
            };
            Dictionary<string, bool> result = new Dictionary<string, bool>(StringComparer.Ordinal);
            for (int i = 0; i < required.Length; i++)
            {
                result[required[i]] = true;
            }
            return result;
        }

        private sealed class Header
        {
            public uint FormatVersion;
            public uint Flags;
            public uint UncompressedSize;
            public uint CompressedSize;
            public ulong FileSize;
            public byte[] SceneSha256;
            public byte[] PayloadSha256;
        }
    }
}
