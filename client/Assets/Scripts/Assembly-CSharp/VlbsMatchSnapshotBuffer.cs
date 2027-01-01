using System;
using System.Collections.Generic;
using Vlbs.Protocol;

public enum MatchSnapshotResult
{
    Pending,
    Completed,
    Error
}

public sealed class VlbsMatchSnapshotBuffer
{
    private readonly List<VlbsRelayEvent> _bufferedEvents = new List<VlbsRelayEvent>();
    private bool _assembling;
    private int _roomId;
    private ulong _snapshotId;
    private uint _chunkSeq;
    private ushort _chunkCount;
    private uint _totalBytes;
    private byte[][] _chunks;
    private bool[] _received;
    private int _receivedCount;
    private int _receivedBytes;
    private bool _hasSnapshot;
    private int _snapshotRoomId;
    private uint _lastAppliedSeq;

    public bool IsAssembling
    {
        get { return _assembling; }
    }

    public uint LastAppliedSeq
    {
        get { return _lastAppliedSeq; }
    }

    public void Reset()
    {
        ClearAssembly();
        _bufferedEvents.Clear();
        _hasSnapshot = false;
        _snapshotRoomId = 0;
        _lastAppliedSeq = 0;
    }

    public void ResetForRoom(int roomId)
    {
        if (roomId != 0 && _hasSnapshot && _snapshotRoomId == roomId)
        {
            return;
        }
        Reset();
    }

    public MatchSnapshotResult AddChunk(VlbsMatchSnapshot chunk, out VlbsMatchSnapshot completed, out VlbsErrorCode error)
    {
        completed = null;
        if (!ValidateChunk(chunk, out error))
        {
            ClearAssembly();
            return MatchSnapshotResult.Error;
        }
        if (!MatchesCurrent(chunk))
        {
            StartAssembly(chunk);
        }
        if (!AppendChunk(chunk, out error))
        {
            ClearAssembly();
            return MatchSnapshotResult.Error;
        }
        if (_receivedCount < _chunkCount)
        {
            return MatchSnapshotResult.Pending;
        }
        completed = BuildSnapshot();
        ClearAssembly();
        if (completed == null)
        {
            error = VlbsErrorCode.BadProtocol;
            return MatchSnapshotResult.Error;
        }
        return MatchSnapshotResult.Completed;
    }

    public bool IsSnapshotOlder(VlbsMatchSnapshot snapshot)
    {
        // Равный Seq допускаем: resync после загрузки сцены должен переиграть кэш,
        // даже если новых событий не было (повторное применение идемпотентно).
        return snapshot != null
            && _hasSnapshot
            && snapshot.RoomId == _snapshotRoomId
            && snapshot.Seq < _lastAppliedSeq;
    }

    public bool ApplySnapshot(VlbsMatchSnapshot snapshot)
    {
        if (snapshot == null)
        {
            return false;
        }
        if (_hasSnapshot && snapshot.RoomId == _snapshotRoomId && snapshot.Seq < _lastAppliedSeq)
        {
            return false;
        }
        if (!_hasSnapshot || _snapshotRoomId != snapshot.RoomId)
        {
            _snapshotRoomId = snapshot.RoomId;
            _lastAppliedSeq = 0;
        }
        _hasSnapshot = true;
        if (snapshot.Seq > _lastAppliedSeq)
        {
            _lastAppliedSeq = snapshot.Seq;
        }
        return true;
    }

    public bool IsStaleEvent(VlbsRelayEvent relayEvent)
    {
        return _hasSnapshot
            && relayEvent != null
            && relayEvent.RoomId == _snapshotRoomId
            && relayEvent.Seq <= _lastAppliedSeq;
    }

    public void MarkEventApplied(VlbsRelayEvent relayEvent)
    {
        if (relayEvent == null || !_hasSnapshot || relayEvent.RoomId != _snapshotRoomId)
        {
            return;
        }
        if (relayEvent.Seq > _lastAppliedSeq)
        {
            _lastAppliedSeq = relayEvent.Seq;
        }
    }

    public void BufferEvent(VlbsRelayEvent relayEvent)
    {
        if (relayEvent == null)
        {
            return;
        }
        while (_bufferedEvents.Count >= VlbsConstants.MaxBufferedEvents)
        {
            _bufferedEvents.RemoveAt(0);
        }
        _bufferedEvents.Add(relayEvent);
    }

    public List<VlbsRelayEvent> DrainBufferedAfter(VlbsMatchSnapshot snapshot)
    {
        if (snapshot == null)
        {
            return new List<VlbsRelayEvent>();
        }
        return DrainBufferedAfter(snapshot.RoomId, snapshot.Seq);
    }

    public List<VlbsRelayEvent> DrainBufferedAfter(int roomId, uint seq)
    {
        List<VlbsRelayEvent> result = new List<VlbsRelayEvent>();
        for (int i = 0; i < _bufferedEvents.Count; i++)
        {
            VlbsRelayEvent item = _bufferedEvents[i];
            if (item != null && item.RoomId == roomId && item.Seq > seq)
            {
                result.Add(item);
            }
        }
        result.Sort((left, right) => left.Seq.CompareTo(right.Seq));
        _bufferedEvents.Clear();
        return result;
    }

    private static bool ValidateChunk(VlbsMatchSnapshot chunk, out VlbsErrorCode error)
    {
        error = VlbsErrorCode.None;
        if (chunk == null || chunk.ChunkCount == 0 || chunk.ChunkIndex >= chunk.ChunkCount)
        {
            error = VlbsErrorCode.BadProtocol;
            return false;
        }
        byte[] data = chunk.Data ?? new byte[0];
        if (chunk.TotalBytes > VlbsConstants.MaxSnapshotBytes
            || data.Length > VlbsConstants.MaxSnapshotChunkBytes)
        {
            error = VlbsErrorCode.SnapshotTooLarge;
            return false;
        }
        return true;
    }

    private bool MatchesCurrent(VlbsMatchSnapshot chunk)
    {
        return _assembling
            && _roomId == chunk.RoomId
            && _snapshotId == chunk.SnapshotId
            && _chunkSeq == chunk.Seq;
    }

    private void StartAssembly(VlbsMatchSnapshot chunk)
    {
        ClearAssembly();
        _assembling = true;
        _roomId = chunk.RoomId;
        _snapshotId = chunk.SnapshotId;
        _chunkSeq = chunk.Seq;
        _totalBytes = chunk.TotalBytes;
        _chunkCount = chunk.ChunkCount;
        _chunks = new byte[chunk.ChunkCount][];
        _received = new bool[chunk.ChunkCount];
    }

    private bool AppendChunk(VlbsMatchSnapshot chunk, out VlbsErrorCode error)
    {
        error = VlbsErrorCode.None;
        if (chunk.TotalBytes != _totalBytes || chunk.ChunkCount != _chunkCount)
        {
            error = VlbsErrorCode.BadProtocol;
            return false;
        }
        if (_received[chunk.ChunkIndex])
        {
            return true;
        }
        byte[] data = chunk.Data ?? new byte[0];
        if (_receivedBytes + data.Length > _totalBytes)
        {
            error = VlbsErrorCode.BadProtocol;
            return false;
        }
        _chunks[chunk.ChunkIndex] = data;
        _received[chunk.ChunkIndex] = true;
        _receivedCount++;
        _receivedBytes += data.Length;
        return true;
    }

    private VlbsMatchSnapshot BuildSnapshot()
    {
        byte[] body = AssembleBody();
        if (body == null)
        {
            return null;
        }
        return new VlbsMatchSnapshot
        {
            RoomId = _roomId,
            SnapshotId = _snapshotId,
            Seq = _chunkSeq,
            ChunkIndex = 0,
            ChunkCount = 1,
            TotalBytes = _totalBytes,
            Data = body
        };
    }

    private byte[] AssembleBody()
    {
        if (_receivedBytes != _totalBytes)
        {
            return null;
        }
        byte[] body = new byte[_totalBytes];
        int offset = 0;
        for (int i = 0; i < _chunkCount; i++)
        {
            byte[] data = _chunks[i] ?? new byte[0];
            Buffer.BlockCopy(data, 0, body, offset, data.Length);
            offset += data.Length;
        }
        return body;
    }

    private void ClearAssembly()
    {
        _assembling = false;
        _roomId = 0;
        _snapshotId = 0;
        _chunkSeq = 0;
        _totalBytes = 0;
        _chunkCount = 0;
        _chunks = null;
        _received = null;
        _receivedCount = 0;
        _receivedBytes = 0;
    }
}
