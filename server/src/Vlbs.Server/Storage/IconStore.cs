using System;
using System.IO;
using Vlbs.Protocol;

namespace Vlbs.Server.Storage
{
    public sealed class IconStore
    {
        private static readonly byte[] Empty = Array.Empty<byte>();

        public byte[] Bytes { get; }

        public bool HasIcon => Bytes.Length > 0;

        public IconStore(byte[] bytes = null)
        {
            Bytes = IsValidJpeg(bytes) ? Copy(bytes) : Empty;
        }

        public static IconStore LoadFromFile(string path, Action<string> log = null)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Log(log, "icon: none (file not found: " + path + ")");
                return new IconStore();
            }
            try
            {
                long length = new FileInfo(path).Length;
                if (length <= 0 || length > VlbsConstants.MaxIconBytes)
                {
                    Log(log, "icon: none (invalid size " + length + " bytes)");
                    return new IconStore();
                }
                byte[] bytes = File.ReadAllBytes(path);
                IconStore store = new IconStore(bytes);
                Log(log, store.HasIcon ? "icon: " + store.Bytes.Length + " bytes" : "icon: none (not a JPEG)");
                return store;
            }
            catch (IOException exception)
            {
                Log(log, "icon: none (read failed: " + exception.Message + ")");
                return new IconStore();
            }
            catch (UnauthorizedAccessException exception)
            {
                Log(log, "icon: none (read failed: " + exception.Message + ")");
                return new IconStore();
            }
        }

        public VlbsIconChunk ReadChunk(ulong requestId, int offset)
        {
            if (!HasIcon || offset < 0 || offset >= Bytes.Length)
            {
                return NoIcon(requestId);
            }
            int count = Math.Min(Bytes.Length - offset, VlbsConstants.IconChunkSize);
            byte[] data = new byte[count];
            Buffer.BlockCopy(Bytes, offset, data, 0, count);
            return new VlbsIconChunk
            {
                RequestId = requestId,
                Offset = offset,
                TotalSize = Bytes.Length,
                Data = data,
                Last = offset + count >= Bytes.Length
            };
        }

        private static VlbsIconChunk NoIcon(ulong requestId)
        {
            return new VlbsIconChunk
            {
                RequestId = requestId,
                Offset = 0,
                TotalSize = 0,
                Data = Empty,
                Last = true
            };
        }

        private static bool IsValidJpeg(byte[] bytes)
        {
            return bytes != null
                && bytes.Length > 0
                && bytes.Length <= VlbsConstants.MaxIconBytes
                && bytes.Length >= 2
                && bytes[0] == 0xFF
                && bytes[1] == 0xD8;
        }

        private static byte[] Copy(byte[] bytes)
        {
            byte[] copy = new byte[bytes.Length];
            Buffer.BlockCopy(bytes, 0, copy, 0, bytes.Length);
            return copy;
        }

        private static void Log(Action<string> log, string message)
        {
            if (log != null)
            {
                log(message);
            }
        }
    }
}
