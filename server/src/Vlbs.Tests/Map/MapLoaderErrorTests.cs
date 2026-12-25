using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapLoaderErrorTests
    {
        [Fact]
        public void Load_MissingFileAndBlankArguments_AreRejected()
        {
            using TempDirectory directory = new TempDirectory();
            MapTestSupport.ExpectFormatError(
                () => MapLoader.Load(directory.Combine("absent.bsmap")), "файл карты не найден");
            Assert.Throws<ArgumentException>(() => MapLoader.Load((string)null));
            Assert.Throws<ArgumentException>(() => MapLoader.Load("   "));
            Assert.Throws<ArgumentException>(() => MapLoader.Load(null, new MapManifestEntry()));
            Assert.Throws<ArgumentException>(() => MapLoader.Load(" ", new MapManifestEntry()));
            Assert.Throws<ArgumentNullException>(() => MapLoader.Parse(null, "x.bsmap"));
        }

        [Fact]
        public void Parse_ShortAndMalformedHeaders_AreRejectedWithOffsets()
        {
            byte[] valid = MapFixtureBuilder.CreateValid().BuildFile();
            MapTestSupport.ExpectFormatError(
                () => MapLoader.Parse(MapTestSupport.Slice(valid, 0, 100), "short.bsmap"),
                "файл короче заголовка BSMAP001", 100);

            byte[] file = (byte[])valid.Clone();
            file[0] = (byte)'X';
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "magic.bsmap"),
                "неверная сигнатура файла", 0);

            file = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(file, 8, 2);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "version.bsmap"),
                "неподдерживаемая версия формата: 2", 8);

            file = (byte[])valid.Clone();
            file[12] = (byte)'9';
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "game.bsmap"),
                "заголовок не для версии игры 6.1.4", 12);

            file = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(file, 20, 0);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "flags0.bsmap"),
                "неподдерживаемые флаги заголовка: 0x00000000", 20);

            file = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(file, 20, 3);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "flags3.bsmap"),
                "неподдерживаемые флаги заголовка: 0x00000003", 20);

            file = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(file, 24, 0);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "uncomp0.bsmap"),
                "недопустимый размер распакованного payload: 0", 24);

            file = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(file, 24, 64 * 1024 * 1024 + 1);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "uncompBig.bsmap"),
                "недопустимый размер распакованного payload", 24);

            file = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(file, 28, 0);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "comp0.bsmap"),
                "недопустимый размер сжатого payload: 0", 28);

            file = (byte[])valid.Clone();
            MapTestSupport.PatchUInt64(file, 32, (ulong)file.Length + 1);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "size.bsmap"),
                "fileSize в заголовке", 32);

            file = (byte[])valid.Clone();
            file[127] = 1;
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "reserved.bsmap"),
                "reserved-байты заголовка должны быть нулевыми", 127);

            file = (byte[])valid.Clone();
            file[72] ^= 0xFF;
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "payloadHash.bsmap"),
                "payloadSha256 не совпадает", 72);
        }

        [Fact]
        public void Parse_TruncatedAppendedGarbageAndSizeMismatchPayloads_AreRejected()
        {
            byte[] valid = MapFixtureBuilder.CreateValid().BuildFile();
            byte[] payload = MapTestSupport.ReadPayload(valid);

            byte[] truncated = MapTestSupport.Slice(valid, 0, valid.Length - 5);
            MapTestSupport.PatchUInt64(truncated, 32, (ulong)truncated.Length);
            MapTestSupport.PatchUInt32(truncated, 28, (uint)(truncated.Length - 128));
            MapFormatException cut = Assert.Throws<MapFormatException>(() => MapLoader.Parse(truncated, "cut.bsmap"));
            Assert.Equal(128, cut.Offset);

            byte[] garbage = (byte[])valid.Clone();
            for (int i = 128; i < garbage.Length; i++)
            {
                garbage[i] = 0xFF;
            }
            MapFormatException badDeflate = Assert.Throws<MapFormatException>(() => MapLoader.Parse(garbage, "garbage.bsmap"));
            Assert.Contains("payload", badDeflate.Message);
            Assert.Equal(128, badDeflate.Offset);

            byte[] tooSmall = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(tooSmall, 24, (uint)payload.Length - 1);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(tooSmall, "extra.bsmap"),
                "лишние данные", 128);

            byte[] tooLarge = (byte[])valid.Clone();
            MapTestSupport.PatchUInt32(tooLarge, 24, (uint)payload.Length + 1);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(tooLarge, "shortPayload.bsmap"),
                "payload распакован не полностью", 128);

            byte[] appended = new byte[valid.Length + 1];
            Buffer.BlockCopy(valid, 0, appended, 0, valid.Length);
            appended[valid.Length] = 7;
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(appended, "appended.bsmap"),
                "fileSize в заголовке", 32);
        }

        [Fact]
        public void Parse_BrokenSectionTable_IsRejected()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            byte[] validPayload = builder.BuildPayload();
            byte[] sceneSha = MapTestSupport.Slice(builder.BuildFile(), 40, 32);

            byte[] payload = (byte[])validPayload.Clone();
            MapTestSupport.PatchUInt32(payload, 0, 0);
            ExpectPayloadError(payload, sceneSha, "недопустимое число секций payload: 0");

            byte[] tiny = new byte[8];
            MapTestSupport.PatchUInt32(tiny, 0, 1);
            ExpectPayloadError(tiny, sceneSha, "таблица секций выходит за границы payload");

            payload = (byte[])validPayload.Clone();
            MapTestSupport.PatchUInt32(payload, 8, 2);
            ExpectPayloadError(payload, sceneSha, "неподдерживаемая версия секции STR : 2");

            payload = (byte[])validPayload.Clone();
            ulong offset = BinaryPrimitives.ReadUInt64LittleEndian(payload.AsSpan(12, 8));
            MapTestSupport.PatchUInt64(payload, 12, offset + 1);
            ExpectPayloadError(payload, sceneSha, "не выровнена на 8 байт");

            payload = (byte[])validPayload.Clone();
            ulong firstOffset = BinaryPrimitives.ReadUInt64LittleEndian(payload.AsSpan(12, 8));
            MapTestSupport.PatchUInt64(payload, 36, firstOffset);
            ExpectPayloadError(payload, sceneSha, "пересекаются");

            payload = (byte[])validPayload.Clone();
            MapTestSupport.PatchUInt64(payload, 20, (ulong)payload.Length + 1);
            ExpectPayloadError(payload, sceneSha, "выходит за границы payload");

            MapFixtureBuilder omitted = MapFixtureBuilder.CreateValid();
            omitted.OmitSections.Add("META");
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(omitted),
                "в payload нет обязательной секции 'META'", 0);

            MapFixtureBuilder duplicated = MapFixtureBuilder.CreateValid();
            duplicated.DuplicateSections.Add("META");
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(duplicated),
                "секция META повторяется");

            MapFixtureBuilder extra = MapFixtureBuilder.CreateValid();
            extra.ExtraSections.Add(new KeyValuePair<string, byte[]>("XTRA", new byte[] { 1, 2, 3 }));
            MapDocument withExtra = MapTestSupport.LoadSynthetic(extra);
            Assert.Empty(withExtra.Anomalies);
        }

        [Fact]
        public void Parse_BrokenSectionContent_IsRejected()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            builder.SectionOverrides["STR "] = new byte[] { 1, 0, 0, 0, 1, 0, 0, 0, 0xFF };
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(builder),
                "строка не является корректным UTF-8");

            builder = MapFixtureBuilder.CreateValid();
            builder.SectionOverrides["HIER"] = new byte[] { 1, 0, 0, 0 };
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(builder),
                "записей GameObject слишком много для секции");

            ExpectMetaError("{not json", "битый JSON в META");
            ExpectMetaError("[]", "META должен быть JSON-объектом");
            ExpectMetaError("{}", "META: нет строкового поля sceneName");
            ExpectMetaError("{\"sceneName\":\"X\",\"modes\":[\"knife\"]}", "META: в modes не целое число");

            builder = MapFixtureBuilder.CreateValid();
            int boxGo = builder.GameObjects[2].Id;
            builder.AddComponent(boxGo, "MonoBehaviour177", new[]
            {
                new MapField("bad", new MapValue { Kind = (MapValueKind)99 })
            });
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(builder),
                "неизвестный тип значения TLV: 99");

            builder = MapFixtureBuilder.CreateValid();
            boxGo = builder.GameObjects[2].Id;
            builder.AddComponent(boxGo, "MonoBehaviour177", new[]
            {
                new MapField("badRef", new MapValue
                {
                    Kind = MapValueKind.Ref,
                    Reference = new MapRef { Kind = 99, TypeName = "", Guid = "" }
                })
            });
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(builder),
                "неизвестный тип ссылки: 99");
        }

        private static void ExpectPayloadError(byte[] payload, byte[] sceneSha, string fragment)
        {
            byte[] file = MapFixtureBuilder.WrapPayload(payload, sceneSha);
            MapTestSupport.ExpectFormatError(() => MapLoader.Parse(file, "payload.bsmap"), fragment);
        }

        private static void ExpectMetaError(string json, string fragment)
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            builder.SectionOverrides["META"] = Encoding.UTF8.GetBytes(json);
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(builder), fragment);
        }
    }
}
