using System;
using System.Threading;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    internal static class SocialUdp
    {
        private static long _nonce;

        public static VlbsSocialRequest Request(
            VlbsSocialAction action,
            ulong requestId,
            int targetId = 0,
            int value = 0,
            string text = "",
            string extra = "",
            ulong clientMessageId = 0,
            long cursor = 0)
        {
            return new VlbsSocialRequest
            {
                RequestId = requestId,
                Action = (byte)action,
                TargetId = targetId,
                Value = value,
                Text = text,
                Extra = extra,
                ClientMessageId = clientMessageId,
                Cursor = cursor
            };
        }

        public static VlbsSocialResponse Send(TestClient client, VlbsSocialRequest request)
        {
            client.Send(VlbsPacketType.SocialRequest, request, client.SessionId);
            return client.Expect(VlbsPacketType.SocialResponse).As<VlbsSocialResponse>();
        }

        public static VlbsSocialResponse Social(
            TestClient client,
            VlbsSocialAction action,
            ulong requestId,
            int targetId = 0,
            int value = 0,
            string text = "",
            string extra = "",
            ulong clientMessageId = 0,
            long cursor = 0)
        {
            return Send(client, Request(
                action, requestId, targetId, value, text, extra, clientMessageId, cursor));
        }

        public static VlbsSocialSync ExpectSync(TestClient client, VlbsSocialEvent expected)
        {
            VlbsSocialSync sync = client.Expect(VlbsPacketType.SocialSync).As<VlbsSocialSync>();
            Assert.Equal((byte)expected, sync.Event);
            return sync;
        }

        public static void Ping(TestClient client)
        {
            ulong nonce = unchecked((ulong)Interlocked.Increment(ref _nonce));
            client.Send(VlbsPacketType.Ping, new VlbsPing { Nonce = nonce }, client.SessionId);
            VlbsPong pong = client.Expect(VlbsPacketType.Pong).As<VlbsPong>();
            Assert.Equal(nonce, pong.Nonce);
        }

        public static void DrainToPong(TestClient client)
        {
            ulong nonce = unchecked((ulong)Interlocked.Increment(ref _nonce));
            client.Send(VlbsPacketType.Ping, new VlbsPing { Nonce = nonce }, client.SessionId);
            while (true)
            {
                ReceivedPacket packet = client.Next();
                if (packet.Packet.Type == VlbsPacketType.Pong)
                {
                    Assert.Equal(nonce, packet.As<VlbsPong>().Nonce);
                    return;
                }
            }
        }

        public static VlbsChatResult SendChat(TestClient client, ulong requestId, string text)
        {
            client.Send(VlbsPacketType.ChatSend, new VlbsChatSend
            {
                RequestId = requestId,
                Text = text
            }, client.SessionId);
            return client.Expect(VlbsPacketType.ChatResult).As<VlbsChatResult>();
        }

        public static VlbsChatHistoryResult History(TestClient client, int limit)
        {
            client.Send(VlbsPacketType.ChatHistory, new VlbsChatHistory { Limit = limit }, client.SessionId);
            return client.Expect(VlbsPacketType.ChatHistoryResult).As<VlbsChatHistoryResult>();
        }

        public static void WaitUntil(Func<bool> condition, string message)
        {
            Assert.True(SpinWait.SpinUntil(condition, 3000), message);
        }
    }
}
