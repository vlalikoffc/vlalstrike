using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class ServerIntegrationTests
    {
        [Fact]
        public void Discovery_ReturnsServerInfo_AndIgnoresGarbage()
        {
            using TestServer server = TestServer.Start();

            VlbsServerInfo info = Discover(server.Port, 777);
            Assert.Equal(777UL, info.Nonce);
            Assert.Equal("Test Server", info.ServerName);
            Assert.Equal(VlbsConstants.ProtocolVersion, info.ProtocolVersion);
            Assert.Equal(VlbsConstants.AppVersion, info.AppVersion);
            Assert.Equal(0, info.Players);
            Assert.Equal(8, info.MaxPlayers);
            Assert.Equal(server.Clock.Now().ToUnixTimeSeconds(), info.Timestamp);

            SendGarbage(server.Port, new byte[] { 1, 2, 3, 4 });
            SendGarbage(server.Port, new byte[30]);
            VlbsServerInfo second = Discover(server.Port, 778);
            Assert.Equal(778UL, second.Nonce);
            Assert.Equal(info.ServerId, second.ServerId);
        }

        [Fact]
        public void FullAuthFlow_OverRealUdp()
        {
            using TestServer server = TestServer.Start();
            using TestClient client = ConnectAndHandshake(server.Port);

            VlbsAuthResult register = client.Authenticate(VlbsPacketType.AuthRegister, new VlbsAuthRegister
            {
                Login = "Player_One",
                Password = "secret1",
                DisplayName = "Игрок"
            });
            Assert.True(register.Ok);
            Assert.Equal(VlbsErrorCode.None, register.ErrorCode);
            Assert.Equal(64, register.Token.Length);
            Assert.Equal("Player_One", register.Profile.Login);
            Assert.Equal("Игрок", register.Profile.DisplayName);
            Assert.Equal(1, register.Profile.Level);
            long accountId = register.Profile.AccountId;

            client.Send(VlbsPacketType.Ping, new VlbsPing { Nonce = 99 }, client.SessionId);
            VlbsPong pong = client.Expect(VlbsPacketType.Pong).As<VlbsPong>();
            Assert.Equal(99UL, pong.Nonce);
            Assert.Equal(server.Clock.Now().ToUnixTimeSeconds(), pong.ServerTime);

            VlbsAuthResult wrong = client.Authenticate(VlbsPacketType.AuthLogin, new VlbsAuthLogin
            {
                Login = "player_one",
                Password = "wrong12"
            });
            Assert.False(wrong.Ok);
            Assert.Equal(VlbsErrorCode.BadCredentials, wrong.ErrorCode);

            VlbsAuthResult duplicate = client.Authenticate(VlbsPacketType.AuthRegister, new VlbsAuthRegister
            {
                Login = "player_one",
                Password = "secret1",
                DisplayName = "Другой"
            });
            Assert.False(duplicate.Ok);
            Assert.Equal(VlbsErrorCode.LoginTaken, duplicate.ErrorCode);

            VlbsAuthResult login = client.Authenticate(VlbsPacketType.AuthLogin, new VlbsAuthLogin
            {
                Login = "PLAYER_ONE",
                Password = "secret1"
            });
            Assert.True(login.Ok);
            Assert.Equal(accountId, login.Profile.AccountId);
            Assert.NotEqual(register.Token, login.Token);

            VlbsAuthResult resume = client.Authenticate(VlbsPacketType.AuthResume, new VlbsAuthResume { Token = login.Token });
            Assert.True(resume.Ok);
            Assert.Equal(accountId, resume.Profile.AccountId);
            Assert.Equal(login.Token, resume.Token);

            VlbsAuthResult badResume = client.Authenticate(VlbsPacketType.AuthResume, new VlbsAuthResume { Token = "garbage" });
            Assert.False(badResume.Ok);
            Assert.Equal(VlbsErrorCode.SessionExpired, badResume.ErrorCode);
        }

        [Fact]
        public void ProtocolErrors_ReturnErrorPacketsAndKeepConnectionUsable()
        {
            using TestServer server = TestServer.Start();
            using TestClient client = ConnectAndHandshake(server.Port);

            client.SendRaw(new byte[] { 1, 2, 3 });
            VlbsError shortPacket = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.BadProtocol, shortPacket.Code);

            byte[] badVersion = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Ping, new VlbsPing { Nonce = 1 }, client.SessionId);
            badVersion[4] = 99;
            client.SendRaw(badVersion);
            VlbsError versionError = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.BadVersion, versionError.Code);

            client.Send(VlbsPacketType.AuthLogin, new VlbsAuthLogin { Login = "abc", Password = "123456" }, client.SessionId + 1);
            VlbsError wrongSession = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.BadProtocol, wrongSession.Code);

            client.SendRaw(VlbsPacketCodec.Encode(new VlbsPacket
            {
                Type = VlbsPacketType.AuthRegister,
                SessionId = client.SessionId,
                Payload = new byte[] { 1 }
            }));
            VlbsError malformedPayload = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.BadProtocol, malformedPayload.Code);

            client.Send(VlbsPacketType.Hello, new VlbsHello
            {
                ClientVersion = VlbsConstants.ProtocolVersion,
                ClientId = "again",
                Nonce = 1
            }, client.SessionId);
            VlbsError secondHello = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.BadProtocol, secondHello.Code);

            client.Send(VlbsPacketType.Ping, new VlbsPing { Nonce = 5 }, client.SessionId);
            Assert.Equal(5UL, client.Expect(VlbsPacketType.Pong).As<VlbsPong>().Nonce);
        }

        [Fact]
        public void BeforeWelcome_OnlyHelloIsAllowed_AndVersionMustMatch()
        {
            using TestServer server = TestServer.Start();
            using TestClient client = new TestClient();
            client.Start();
            Assert.True(client.Connect(server.Port, VlbsConstants.ConnectionKey));

            client.Send(VlbsPacketType.AuthRegister, new VlbsAuthRegister { Login = "abc", Password = "123456" });
            Assert.Equal(VlbsErrorCode.BadProtocol, client.Expect(VlbsPacketType.Error).As<VlbsError>().Code);

            client.Send(VlbsPacketType.Hello, new VlbsHello { ClientVersion = 1, ClientId = "old", Nonce = 1 });
            Assert.Equal(VlbsErrorCode.BadVersion, client.Expect(VlbsPacketType.Error).As<VlbsError>().Code);

            client.Send(VlbsPacketType.Hello, new VlbsHello { ClientVersion = VlbsConstants.ProtocolVersion, ClientId = "ok", Nonce = 1 });
            VlbsWelcome welcome = client.Expect(VlbsPacketType.Welcome).As<VlbsWelcome>();
            Assert.True(welcome.SessionId > 0);
            Assert.Equal("Test Server", welcome.ServerName);
            Assert.Equal(VlbsConstants.HeartbeatIntervalMs, welcome.HeartbeatMs);
            Assert.Equal(8, welcome.MaxPlayers);
        }

        [Fact]
        public void WrongConnectionKey_IsRejected()
        {
            using TestServer server = TestServer.Start();
            using TestClient client = new TestClient();
            client.Start();
            Assert.False(client.Connect(server.Port, "WRONG", 1000));
            Assert.True(client.Disconnected || !client.Connect(server.Port, VlbsConstants.ConnectionKey, 2000));
        }

        [Fact]
        public void MaxPlayers_RejectsExtraClient_ThenAcceptsAfterLeave()
        {
            using TestServer server = TestServer.Start(maxPlayers: 1);
            using TestClient first = ConnectAndHandshake(server.Port);
            Assert.Equal(1, server.Server.ConnectedClients);

            using (TestClient second = new TestClient())
            {
                second.Start();
                Assert.False(second.Connect(server.Port, VlbsConstants.ConnectionKey, 1000));
            }

            first.Dispose();
            bool freed = SpinWait.SpinUntil(() => server.Server.ConnectedClients == 0, 3000);
            Assert.True(freed, "Server did not drop disconnected client");

            using TestClient third = ConnectAndHandshake(server.Port);
            Assert.Equal(1, server.Server.ConnectedClients);
        }

        [Fact]
        public void RateLimit_ReturnsRateLimitedAuthResult()
        {
            using TestServer server = TestServer.Start(rateLimit: 2);
            using TestClient client = ConnectAndHandshake(server.Port);

            Assert.True(client.Authenticate(VlbsPacketType.AuthRegister, new VlbsAuthRegister
            {
                Login = "limited", Password = "secret1", DisplayName = ""
            }).Ok);
            Assert.True(client.Authenticate(VlbsPacketType.AuthLogin, new VlbsAuthLogin
            {
                Login = "limited", Password = "secret1"
            }).Ok);

            VlbsAuthResult limited = client.Authenticate(VlbsPacketType.AuthLogin, new VlbsAuthLogin
            {
                Login = "limited", Password = "secret1"
            });
            Assert.False(limited.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, limited.ErrorCode);

            client.Send(VlbsPacketType.Ping, new VlbsPing { Nonce = 3 }, client.SessionId);
            Assert.Equal(3UL, client.Expect(VlbsPacketType.Pong).As<VlbsPong>().Nonce);
        }

        [Fact]
        public void TwoClients_RegisterDistinctAccounts_AndSeePresence()
        {
            using TestServer server = TestServer.Start();
            using TestClient first = ConnectAndHandshake(server.Port);
            using TestClient second = ConnectAndHandshake(server.Port);

            Assert.NotEqual(first.SessionId, second.SessionId);
            Assert.Equal(2, server.Server.ConnectedClients);

            VlbsAuthResult firstResult = first.Authenticate(VlbsPacketType.AuthRegister, new VlbsAuthRegister
            {
                Login = "alpha", Password = "secret1", DisplayName = "Alpha"
            });
            VlbsAuthResult secondResult = second.Authenticate(VlbsPacketType.AuthRegister, new VlbsAuthRegister
            {
                Login = "beta", Password = "secret1", DisplayName = "Beta"
            });
            Assert.True(firstResult.Ok);
            Assert.True(secondResult.Ok);
            Assert.NotEqual(firstResult.Profile.AccountId, secondResult.Profile.AccountId);

            VlbsServerInfo info = Discover(server.Port, 5);
            Assert.Equal(2, info.Players);
        }

        private static TestClient ConnectAndHandshake(int port)
        {
            TestClient client = new TestClient();
            client.Start();
            client.Handshake(port);
            return client;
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

        private static void SendGarbage(int port, byte[] data)
        {
            using UdpClient udp = new UdpClient();
            udp.Send(data, data.Length, "127.0.0.1", port);
        }
    }
}
