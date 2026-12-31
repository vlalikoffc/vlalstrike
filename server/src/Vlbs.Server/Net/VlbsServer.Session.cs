using System;
using System.Net;
using System.Threading;
using LiteNetLib;
using Vlbs.Protocol;
using Vlbs.Server.Auth;

namespace Vlbs.Server.Net
{
    public sealed partial class VlbsServer
    {
            private void HandleHello(ClientSession session, VlbsPacket packet)
            {
                if (session.Welcomed)
                {
                    SendError(session.Peer, VlbsErrorCode.BadProtocol, "Already welcomed");
                    return;
                }
                VlbsHello hello;
                try
                {
                    hello = VlbsMessages.ParseHello(packet.Payload);
                }
                catch (VlbsProtocolException)
                {
                    SendError(session.Peer, VlbsErrorCode.BadProtocol, "Malformed hello");
                    return;
                }
                if (hello.ClientVersion != VlbsConstants.ProtocolVersion)
                {
                    SendError(session.Peer, VlbsErrorCode.BadVersion, "Protocol version mismatch");
                    return;
                }
                session.Welcomed = true;
                VlbsWelcome welcome = new VlbsWelcome
                {
                    SessionId = session.SessionId,
                    ServerName = _options.ServerName,
                    ServerTime = _clock().ToUnixTimeSeconds(),
                    MaxPlayers = (ushort)_options.MaxPlayers,
                    HeartbeatMs = VlbsConstants.HeartbeatIntervalMs
                };
                Send(session, VlbsPacketType.Welcome, welcome);
            }

            private void HandleRegister(ClientSession session, VlbsAuthRegister request)
            {
                if (!AllowAuth(session))
                {
                    SendAuthResult(session, AuthOutcome.Fail(VlbsErrorCode.RateLimited));
                    return;
                }
                AuthOutcome outcome = _auth.Register(request.Login, request.Password, request.DisplayName, session.SessionId);
                ApplyAuthOutcome(session, outcome);
            }

            private void HandleLogin(ClientSession session, VlbsAuthLogin request)
            {
                if (!AllowAuth(session))
                {
                    SendAuthResult(session, AuthOutcome.Fail(VlbsErrorCode.RateLimited));
                    return;
                }
                AuthOutcome outcome = _auth.Login(request.Login, request.Password, session.SessionId);
                ApplyAuthOutcome(session, outcome);
            }

            private void HandleResume(ClientSession session, VlbsAuthResume request)
            {
                if (!AllowAuth(session))
                {
                    SendAuthResult(session, AuthOutcome.Fail(VlbsErrorCode.RateLimited));
                    return;
                }
                AuthOutcome outcome = _auth.Resume(request.Token, session.SessionId);
                ApplyAuthOutcome(session, outcome);
            }

            private void HandlePing(ClientSession session, VlbsPing ping)
            {
                Send(session, VlbsPacketType.Pong, new VlbsPong
                {
                    Nonce = ping.Nonce,
                    ServerTime = _clock().ToUnixTimeSeconds()
                });
            }

            private bool AllowAuth(ClientSession session)
            {
                IPAddress address = session.Peer.Address;
                string key = address == null ? string.Empty : address.ToString();
                return _rateLimiter.Allow(key, _clock());
            }

            private void LogAuthResult(AuthOutcome outcome)
            {
                if (outcome.Ok)
                {
                    _log("auth ok, account " + outcome.Profile.AccountId);
                }
                else
                {
                    _log("auth failed: " + outcome.Error);
                }
            }

            private void SendAuthResult(ClientSession session, AuthOutcome outcome)
            {
                Send(session, VlbsPacketType.AuthResult, outcome.ToResult());
            }

            private void SendError(NetPeer peer, VlbsErrorCode code, string message)
            {
                ClientSession session = FindSession(peer);
                if (session == null)
                {
                    return;
                }
                Send(session, VlbsPacketType.Error, new VlbsError { Code = code, Message = message });
            }

            private void Send(ClientSession session, VlbsPacketType type, object message)
            {
                SendOnChannel(session, type, message, 0, DeliveryMethod.ReliableOrdered);
            }

            private void SendOnChannel(
                ClientSession session,
                VlbsPacketType type,
                object message,
                byte channel,
                DeliveryMethod deliveryMethod)
            {
                byte[] payload = VlbsMessageCodec.EncodePayload(type, message);
                VlbsPacket packet = new VlbsPacket
                {
                    Type = type,
                    SessionId = session.SessionId,
                    Sequence = ++session.Sequence,
                    Payload = payload
                };
                byte[] datagram = VlbsPacketCodec.Encode(packet);
                session.Peer.Send(datagram, channel, deliveryMethod);
            }

            private ClientSession FindSession(NetPeer peer)
            {
                lock (_sessionsLock)
                {
                    ClientSession session;
                    return _sessions.TryGetValue(peer.Id, out session) ? session : null;
                }
            }

            private ulong NextSessionId()
            {
                long value = Interlocked.Increment(ref _lastSessionId);
                return unchecked((ulong)value);
            }
    }
}
