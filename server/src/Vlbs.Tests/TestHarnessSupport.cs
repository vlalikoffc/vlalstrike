using System;
using System.Collections.Concurrent;
using System.IO;
using Vlbs.Protocol;

namespace Vlbs.Tests
{
    public sealed class TempDatabase : IDisposable
    {
        public string Path { get; }

        public TempDatabase()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "vlbs-test-" + Guid.NewGuid().ToString("N") + ".db");
        }

        public void Dispose()
        {
            DeleteIfExists(Path);
            DeleteIfExists(Path + "-wal");
            DeleteIfExists(Path + "-shm");
        }

        private static void DeleteIfExists(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (IOException)
            {
            }
        }
    }

    public sealed class ManualClock
    {
        private DateTimeOffset _now = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

        public DateTimeOffset Now()
        {
            return _now;
        }

        public void Advance(TimeSpan delta)
        {
            _now = _now.Add(delta);
        }
    }

    public sealed class ReceivedPacket
    {
        public VlbsPacket Packet { get; }
        public byte Channel { get; }

        public ReceivedPacket(VlbsPacket packet, byte channel = 0)
        {
            Packet = packet;
            Channel = channel;
        }

        public T As<T>()
        {
            return (T)VlbsMessageCodec.DecodePayload(Packet.Type, Packet.Payload);
        }
    }
}
