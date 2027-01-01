using System.Collections.Generic;
using Vlbs.Protocol;

public sealed class VlbsMatchSnapshotMember
{
    public int AccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool Online { get; set; }
    public bool IsMaster { get; set; }
    public VlbsProps Props { get; set; }
}

public sealed class VlbsMatchSnapshotData
{
    public int RoomId { get; set; }
    public byte Version { get; set; }
    public string Map { get; set; } = string.Empty;
    public string PreviousMap { get; set; } = string.Empty;
    public string NextMap { get; set; } = string.Empty;
    public bool Of { get; set; }
    public byte Ml { get; set; }
    public int[] C1 { get; set; } = new int[0];
    public int C2 { get; set; }
    public string C3 { get; set; } = string.Empty;
    public int MasterAccountId { get; set; }
    public uint Seq { get; set; }
    public byte Mode { get; set; }
    public int OnlyWeaponId { get; set; }
    public byte Round { get; set; }
    public byte MaxPlayers { get; set; }
    public bool Bomb2 { get; set; }
    public List<VlbsMatchSnapshotMember> Members { get; } = new List<VlbsMatchSnapshotMember>();
    public List<VlbsRelayEvent> Events { get; } = new List<VlbsRelayEvent>();
}

public static class VlbsMatchSnapshotCodec
{
    private const byte SupportedVersion = 2;
    private const int MaxCustomModes = 32;

    public static VlbsMatchSnapshotData Decode(int roomId, byte[] body)
    {
        if (body == null || body.Length == 0)
        {
            throw new VlbsProtocolException("Empty snapshot body");
        }
        if (body.Length > VlbsConstants.MaxSnapshotBytes)
        {
            throw new VlbsProtocolException("Snapshot body is too large", VlbsErrorCode.SnapshotTooLarge);
        }
        VlbsReader reader = new VlbsReader(body);
        byte version = reader.ReadByte();
        if (version != SupportedVersion)
        {
            throw new VlbsProtocolException("Unsupported snapshot version: " + version);
        }
        VlbsMatchSnapshotData data = new VlbsMatchSnapshotData { RoomId = roomId, Version = version };
        ReadProperties(reader, data);
        ReadMembers(reader, data);
        ReadEvents(reader, roomId, data);
        reader.EnsureEnded();
        return data;
    }

    private static void ReadProperties(VlbsReader reader, VlbsMatchSnapshotData data)
    {
        data.Map = reader.ReadString();
        data.PreviousMap = reader.ReadString();
        data.NextMap = reader.ReadString();
        data.Of = reader.ReadBool();
        data.Ml = reader.ReadByte();
        data.C1 = VlbsCodecIO.ReadIntArray(reader, MaxCustomModes, "custom modes");
        data.C2 = reader.ReadInt32();
        data.C3 = reader.ReadString();
        data.MasterAccountId = reader.ReadInt32();
        data.Seq = reader.ReadUInt32();
        data.Mode = reader.ReadByte();
        data.OnlyWeaponId = reader.ReadInt32();
        data.Round = reader.ReadByte();
        data.MaxPlayers = reader.ReadByte();
        data.Bomb2 = reader.ReadBool();
    }

    private static void ReadMembers(VlbsReader reader, VlbsMatchSnapshotData data)
    {
        int count = reader.ReadUInt16();
        if (count > VlbsConstants.MaxRoomPlayersInDetail)
        {
            throw new VlbsProtocolException("Snapshot members count exceeds limit");
        }
        for (int i = 0; i < count; i++)
        {
            VlbsMatchSnapshotMember member = new VlbsMatchSnapshotMember();
            member.AccountId = reader.ReadInt32();
            member.Name = reader.ReadString();
            member.Online = reader.ReadBool();
            member.IsMaster = reader.ReadBool();
            byte[] encodedProps = reader.ReadBytes(VlbsConstants.MaxEventBytes);
            member.Props = encodedProps.Length == 0
                ? new VlbsProps()
                : VlbsEventCodec.DecodeProps(encodedProps);
            data.Members.Add(member);
        }
    }

    private static void ReadEvents(VlbsReader reader, int roomId, VlbsMatchSnapshotData data)
    {
        int count = reader.ReadUInt16();
        if (count > VlbsConstants.MaxBufferedEvents)
        {
            throw new VlbsProtocolException("Snapshot events count exceeds limit");
        }
        for (int i = 0; i < count; i++)
        {
            VlbsRelayEvent relayEvent = new VlbsRelayEvent();
            relayEvent.RoomId = roomId;
            relayEvent.Seq = reader.ReadUInt32();
            relayEvent.SenderActor = reader.ReadInt32();
            relayEvent.EventCode = reader.ReadByte();
            relayEvent.Flags = reader.ReadByte();
            relayEvent.TargetActor = reader.ReadInt32();
            relayEvent.Payload = reader.ReadBytes(VlbsConstants.MaxEventBytes);
            data.Events.Add(relayEvent);
        }
        data.Events.Sort((left, right) => left.Seq.CompareTo(right.Seq));
    }
}
