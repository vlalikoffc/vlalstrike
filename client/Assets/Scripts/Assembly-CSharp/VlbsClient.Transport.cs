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
                case VlbsPacketType.Error:
                    HandleServerError(VlbsMessages.ParseError(packet.Payload));
                    break;
            }
        }
        catch (VlbsProtocolException)
        {
            ResetConnection();
            FailPending(VlbsClientError.BadResponse);
        }
    }

    private void HandlePong(VlbsPong pong)
    {
        if (pong.Nonce == _pingNonce)
        {
            _lastPongTime = Time.unscaledTime;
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
        _phaseDeadline = Time.unscaledTime + HandshakeTimeout;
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
        _sessionId = 0;
        _state = ClientState.Idle;
        FailPending(VlbsClientError.Disconnected);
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
        if (_state != ClientState.Discovering || _net == null)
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
        if (packet.Type != VlbsPacketType.ServerInfo)
        {
            return;
        }
        VlbsServerInfo info;
        try
        {
            info = VlbsMessages.ParseServerInfo(packet.Payload);
        }
        catch (VlbsProtocolException)
        {
            return;
        }
        if (info.Nonce != _discoverNonce || info.ProtocolVersion != VlbsConstants.ProtocolVersion)
        {
            return;
        }
        _serverName = info.ServerName ?? string.Empty;
        _state = ClientState.Connecting;
        _phaseDeadline = Time.unscaledTime + HandshakeTimeout;
        _net.Connect(remoteEndPoint, VlbsConstants.ConnectionKey);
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
