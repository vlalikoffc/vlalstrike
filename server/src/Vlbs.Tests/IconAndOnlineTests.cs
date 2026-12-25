using System;
using System.IO;
using System.Net;
using Vlbs.Protocol;
using Vlbs.Server;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class IconAndOnlineTests
    {
        [Fact]
        public void Options_DefaultMaxPlayersIs1536_AndIconCanBeOverridden()
        {
            ServerOptions defaults = ServerOptions.Parse(Array.Empty<string>());
            Assert.Equal(1536, defaults.MaxPlayers);
            Assert.Equal(VlbsConstants.DefaultMaxPlayers, defaults.MaxPlayers);
            Assert.Equal(Path.Combine("data", "icon.jpg"), defaults.IconPath);

            ServerOptions custom = ServerOptions.Parse(new[] { "--max-players", "42", "--icon", "custom/logo.jpg" });
            Assert.Equal(42, custom.MaxPlayers);
            Assert.Equal("custom/logo.jpg", custom.IconPath);

            Assert.Contains("--max-players 1536", ServerOptions.Usage);
            Assert.Contains("--icon", ServerOptions.Usage);
            Assert.Throws<ArgumentException>(() => ServerOptions.Parse(new[] { "--icon", "  " }));
        }

        [Fact]
        public void Protocol_IconMessagesRoundtrip()
        {
            Roundtrip(VlbsPacketType.IconRequest, new VlbsIconRequest { RequestId = 9, Offset = 24576 });
            Roundtrip(VlbsPacketType.IconRequest, new VlbsIconRequest { RequestId = 10, Offset = -5 });
            Roundtrip(VlbsPacketType.IconChunk, new VlbsIconChunk
            {
                RequestId = 11, Offset = 0, TotalSize = 0, Data = Array.Empty<byte>(), Last = true
            });
            Roundtrip(VlbsPacketType.IconChunk, new VlbsIconChunk
            {
                RequestId = 12, Offset = 4096, TotalSize = 300000, Data = MakeIcon(VlbsConstants.IconChunkSize), Last = false
            });
        }

        [Fact]
        public void Protocol_RejectsOversizedIconChunkData()
        {
            VlbsIconChunk oversized = new VlbsIconChunk
            {
                RequestId = 1, Offset = 0, TotalSize = 100000, Data = new byte[VlbsConstants.IconChunkSize + 1], Last = true
            };
            byte[] payload = VlbsIconMessages.EncodeChunk(oversized);
            Assert.Throws<VlbsProtocolException>(() => VlbsIconMessages.ParseChunk(payload));

            VlbsWriter writer = new VlbsWriter();
            Assert.Throws<VlbsProtocolException>(() => writer.WriteBytes(new byte[70000]));
        }

        [Fact]
        public void Store_ValidatesJpegAndLimits()
        {
            byte[] valid = MakeIcon(1024);
            IconStore store = new IconStore(valid);
            Assert.True(store.HasIcon);
            Assert.Equal(valid.Length, store.Bytes.Length);

            Assert.False(new IconStore().HasIcon);
            Assert.False(new IconStore(Array.Empty<byte>()).HasIcon);
            Assert.False(new IconStore(new byte[] { 0x89, 0x50, 0x4E, 0x47 }).HasIcon);
            Assert.False(new IconStore(new byte[] { 0xFF }).HasIcon);

            byte[] tooLarge = new byte[VlbsConstants.MaxIconBytes + 1];
            tooLarge[0] = 0xFF;
            tooLarge[1] = 0xD8;
            Assert.False(new IconStore(tooLarge).HasIcon);

            byte[] maxSize = new byte[VlbsConstants.MaxIconBytes];
            maxSize[0] = 0xFF;
            maxSize[1] = 0xD8;
            Assert.True(new IconStore(maxSize).HasIcon);
        }

        [Fact]
        public void Store_LoadFromFile_HandlesMissingInvalidAndValidFiles()
        {
            string directory = Path.Combine(Path.GetTempPath(), "vlbs-icon-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                Assert.False(IconStore.LoadFromFile(Path.Combine(directory, "missing.jpg")).HasIcon);
                Assert.False(IconStore.LoadFromFile(null).HasIcon);

                string emptyPath = Path.Combine(directory, "empty.jpg");
                File.WriteAllBytes(emptyPath, Array.Empty<byte>());
                Assert.False(IconStore.LoadFromFile(emptyPath).HasIcon);

                string textPath = Path.Combine(directory, "text.jpg");
                File.WriteAllText(textPath, "not a jpeg");
                Assert.False(IconStore.LoadFromFile(textPath).HasIcon);

                byte[] valid = MakeIcon(2048);
                string validPath = Path.Combine(directory, "icon.jpg");
                File.WriteAllBytes(validPath, valid);
                IconStore loaded = IconStore.LoadFromFile(validPath);
                Assert.True(loaded.HasIcon);
                Assert.Equal(valid, loaded.Bytes);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void Store_SplitsChunksAndHandlesInvalidOffsets()
        {
            byte[] icon = MakeIcon(VlbsConstants.IconChunkSize * 2 + 5);
            IconStore store = new IconStore(icon);

            VlbsIconChunk first = store.ReadChunk(7, 0);
            Assert.Equal(7UL, first.RequestId);
            Assert.Equal(0, first.Offset);
            Assert.Equal(icon.Length, first.TotalSize);
            Assert.Equal(VlbsConstants.IconChunkSize, first.Data.Length);
            Assert.False(first.Last);

            VlbsIconChunk middle = store.ReadChunk(7, VlbsConstants.IconChunkSize);
            Assert.Equal(VlbsConstants.IconChunkSize, middle.Offset);
            Assert.Equal(VlbsConstants.IconChunkSize, middle.Data.Length);
            Assert.False(middle.Last);

            VlbsIconChunk last = store.ReadChunk(7, VlbsConstants.IconChunkSize * 2);
            Assert.Equal(5, last.Data.Length);
            Assert.True(last.Last);

            AssertNoIcon(store.ReadChunk(7, -1), 7);
            AssertNoIcon(store.ReadChunk(7, icon.Length), 7);
            AssertNoIcon(new IconStore().ReadChunk(8, 0), 8);
        }

        [Fact]
        public void Server_ServesIconChunksBeforeAuth_AndCountsOnlyAuthenticatedPeers()
        {
            byte[] icon = MakeIcon(VlbsConstants.IconChunkSize * 2 + 123);
            using TestServer server = TestServer.Start(iconStore: new IconStore(icon));
            using TestClient client = Connect(server.Port);

            Assert.Equal(0, Discover(server.Port, 1).Players);
            Assert.Equal(0, server.Registry.OnlinePeerCount);

            byte[] downloaded = DownloadIcon(client, 55, out int totalSize);
            Assert.Equal(icon.Length, totalSize);
            Assert.Equal(icon, downloaded);

            VlbsAuthResult auth = MenuIntegrationSupport.Register(client, "iconuser", "Icon User");
            Assert.True(auth.Ok);
            Assert.Equal(1, server.Registry.OnlinePeerCount);
            VlbsServerInfo info = Discover(server.Port, 2);
            Assert.Equal(1, info.Players);
            Assert.Equal(8, info.MaxPlayers);
        }

        [Fact]
        public void Server_WithoutIconOrBadOffset_SendsEmptyFinalChunk()
        {
            using (TestServer server = TestServer.Start())
            using (TestClient client = Connect(server.Port))
            {
                AssertNoIcon(RequestChunk(client, 21, 0), 21);
                AssertNoIcon(RequestChunk(client, 22, 1024), 22);
            }

            using (TestServer server = TestServer.Start(iconStore: new IconStore(new byte[] { 1, 2, 3 })))
            using (TestClient client = Connect(server.Port))
            {
                AssertNoIcon(RequestChunk(client, 23, 0), 23);
            }

            byte[] icon = MakeIcon(4096);
            using (TestServer server = TestServer.Start(iconStore: new IconStore(icon)))
            using (TestClient client = Connect(server.Port))
            {
                AssertNoIcon(RequestChunk(client, 24, -1), 24);
                AssertNoIcon(RequestChunk(client, 25, icon.Length), 25);
                AssertNoIcon(RequestChunk(client, 26, int.MaxValue), 26);
            }
        }

        [Fact]
        public void Server_WelcomeAndDiscoveryUseConfiguredMaxPlayers()
        {
            using TestServer server = TestServer.Start(maxPlayers: VlbsConstants.DefaultMaxPlayers);
            using TestClient client = new TestClient();
            client.Start();
            Assert.True(client.Connect(server.Port, VlbsConstants.ConnectionKey));
            client.Send(VlbsPacketType.Hello, new VlbsHello
            {
                ClientVersion = VlbsConstants.ProtocolVersion,
                ClientId = "max-players-test",
                Nonce = 1
            });
            VlbsWelcome welcome = client.Expect(VlbsPacketType.Welcome).As<VlbsWelcome>();
            Assert.Equal(1536, welcome.MaxPlayers);
            Assert.Equal(1536, Discover(server.Port, 3).MaxPlayers);
        }

        private static TestClient Connect(int port)
        {
            TestClient client = new TestClient();
            client.Start();
            client.Handshake(port);
            return client;
        }

        private static VlbsIconChunk RequestChunk(TestClient client, ulong requestId, int offset)
        {
            client.Send(VlbsPacketType.IconRequest, new VlbsIconRequest { RequestId = requestId, Offset = offset }, client.SessionId);
            return client.Expect(VlbsPacketType.IconChunk).As<VlbsIconChunk>();
        }

        private static byte[] DownloadIcon(TestClient client, ulong requestId, out int totalSize)
        {
            using MemoryStream stream = new MemoryStream();
            totalSize = 0;
            int offset = 0;
            for (int guard = 0; guard < 1000; guard++)
            {
                VlbsIconChunk chunk = RequestChunk(client, requestId, offset);
                Assert.Equal(requestId, chunk.RequestId);
                Assert.Equal(offset, chunk.Offset);
                Assert.True(chunk.Data.Length <= VlbsConstants.IconChunkSize);
                totalSize = chunk.TotalSize;
                stream.Write(chunk.Data, 0, chunk.Data.Length);
                offset += chunk.Data.Length;
                if (chunk.Last)
                {
                    return stream.ToArray();
                }
            }
            throw new InvalidOperationException("Icon download did not finish");
        }

        private static void AssertNoIcon(VlbsIconChunk chunk, ulong requestId)
        {
            Assert.Equal(requestId, chunk.RequestId);
            Assert.Equal(0, chunk.Offset);
            Assert.Equal(0, chunk.TotalSize);
            Assert.Empty(chunk.Data);
            Assert.True(chunk.Last);
        }

        private static VlbsServerInfo Discover(int port, ulong nonce)
        {
            using TestClient client = new TestClient();
            client.Start();
            byte[] request = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Discover, new VlbsDiscover { Nonce = nonce });
            Assert.True(client.SendUnconnected(request, new IPEndPoint(IPAddress.Loopback, port)));
            ReceivedPacket response = client.NextUnconnected();
            Assert.Equal(VlbsPacketType.ServerInfo, response.Packet.Type);
            return response.As<VlbsServerInfo>();
        }

        private static byte[] MakeIcon(int size)
        {
            byte[] bytes = new byte[size];
            for (int i = 0; i < size; i++)
            {
                bytes[i] = (byte)(i % 251);
            }
            bytes[0] = 0xFF;
            bytes[1] = 0xD8;
            return bytes;
        }

        private static void Roundtrip(VlbsPacketType type, object message)
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 123, 45);
            Assert.True(datagram.Length <= VlbsConstants.HeaderSize + VlbsConstants.MaxPayloadLength);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            Assert.Equal(type, packet.Type);
            object decoded = VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(
                System.Text.Json.JsonSerializer.Serialize(message),
                System.Text.Json.JsonSerializer.Serialize(decoded));
        }
    }
}
