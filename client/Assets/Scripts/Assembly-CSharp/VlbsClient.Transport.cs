using System.Net;
using System.Net.Sockets;
using LiteNetLib;
using LiteNetLib.Utils;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient : INetEventListener
{
    private void HandlePacket(NetPeer peer, VlbsPacket packet)
    {
        if (peer != _peer)
        {
            return;
        }
        try
        {
            switch (packet.Type)
            {
                case VlbsPacketType.Welcome:
                    HandleWelcome(VlbsMessages.ParseWelcome(packet.Payload));
                    break;
                case VlbsPacketType.AuthResult:
                    HandleAuthResult(VlbsMessages.ParseAuthResult(packet.Payload));
                    break;
                case VlbsPacketType.Pong:
                    HandlePong(VlbsMessages.ParsePong(packet.Payload));
                    break;
                case VlbsPacketType.MenuResponse:
                    HandleMenuResponse(VlbsMenuMessages.ParseResponse(packet.Payload));
                    break;
                case VlbsPacketType.ProfileSync:
                    HandleProfileSync(VlbsMenuMessages.ParseProfileSync(packet.Payload));
                    break;
                case VlbsPacketType.IconChunk:
                    HandleIconChunk(VlbsIconMessages.ParseChunk(packet.Payload));
                    break;
                case VlbsPacketType.SocialResponse:
                    HandleSocialResponse(VlbsSocialMessages.ParseResponse(packet.Payload));
                    break;
                case VlbsPacketType.SocialSync:
                    HandleSocialSync(VlbsSocialMessages.ParseSync(packet.Payload));
                    break;
                case VlbsPacketType.ChatResult:
                    HandleChatResult(VlbsChatMessages.ParseResult(packet.Payload));
                    break;
                case VlbsPacketType.ChatHistoryResult:
                    HandleChatHistoryResult(VlbsChatMessages.ParseHistoryResult(packet.Payload));
                    break;
                case VlbsPacketType.ChatPush:
                    HandleChatPush(VlbsChatMessages.ParsePush(packet.Payload));
                    break;
                case VlbsPacketType.RoomResponse:
                    HandleRoomResponse(VlbsRoomMessages.ParseResponse(packet.Payload));
                    break;
                case VlbsPacketType.RoomSync:
                    HandleRoomSync(VlbsRoomMessages.ParseSync(packet.Payload));
                    break;
                case VlbsPacketType.RoomListPush:
                    HandleRoomListPush(VlbsRoomMessages.ParseListPush(packet.Payload));
                    break;
                case VlbsPacketType.MatchSnapshot:
                    HandleMatchSnapshotPayload(packet.Payload);
                    break;
                case VlbsPacketType.RelayEvent:
                    HandleRelayEvent(VlbsMatchMessages.ParseRelayEvent(packet.Payload));
                    break;
                case VlbsPacketType.Error:
                    HandleServerError(VlbsMessages.ParseError(packet.Payload));
                    break;
            }
        }
        catch (VlbsProtocolException exception)
        {
            Debug.LogWarning("[VLBS] Bad " + packet.Type + " packet: " + exception.ErrorCode
                + " (" + exception.Message + ")");
            DropConnection(VlbsClientError.BadResponse, true);
        }
    }

    private void HandlePong(VlbsPong pong)
    {
        if (pong.Nonce == _pingNonce)
        {
            _lastPongTime = Time.unscaledTime;
            UpdateServerClock(pong.ServerTime, "pong");
        }
    }

    public void OnConnectionRequest(ConnectionRequest request)
    {
        request.Reject();
    }

    public void OnPeerConnected(NetPeer peer)
    {
        if (_state != ClientState.Connecting)
        {
            _net.DisconnectPeer(peer);
            return;
        }
        _peer = peer;
        _state = ClientState.Handshaking;
        _phaseDeadline = Time.unscaledTime + ConnectionTimeout;
        VlbsHello hello = new VlbsHello
        {
            ClientVersion = VlbsConstants.ProtocolVersion,
            ClientId = LoadClientId(),
            Nonce = NextNonce()
        };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Hello, hello);
        peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
    }

    public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
    {
        if (peer != _peer)
        {
            return;
        }
        _peer = null;
        DropConnectionState(VlbsClientError.Disconnected, true);
    }

    public void OnNetworkError(IPEndPoint endPoint, SocketError socketError)
    {
    }

    public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
    {
        byte[] data;
        try
        {
            data = reader.GetRemainingBytes();
        }
        finally
        {
            reader.Recycle();
        }
        VlbsPacket packet;
        try
        {
            packet = VlbsPacketCodec.Decode(data);
        }
        catch (VlbsProtocolException)
        {
            return;
        }
        HandlePacket(peer, packet);
    }

    public void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType)
    {
        byte[] data;
        try
        {
            data = reader.GetRemainingBytes();
        }
        finally
        {
            reader.Recycle();
        }
        if (_net == null)
        {
            return;
        }
        VlbsPacket packet;
        try
        {
            packet = VlbsPacketCodec.Decode(data);
        }
        catch (VlbsProtocolException)
        {
            return;
        }
        HandleUnconnectedPacket(remoteEndPoint, packet);
    }

    public void OnNetworkLatencyUpdate(NetPeer peer, int latency)
    {
    }

    public void OnMessageDelivered(NetPeer peer, object userData)
    {
    }

    public void OnPeerAddressChanged(NetPeer peer, IPEndPoint previousAddress)
    {
    }

    public void OnNtpResponse(NtpPacket packet)
    {
    }
}
