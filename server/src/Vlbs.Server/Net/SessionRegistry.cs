using System;
using System.Collections.Generic;

namespace Vlbs.Server.Net
{
    public sealed class SessionRegistry
    {
        private readonly object _gate = new object();
        private readonly Dictionary<long, HashSet<int>> _peersByAccount = new Dictionary<long, HashSet<int>>();
        private readonly Dictionary<int, long> _accountByPeer = new Dictionary<int, long>();

        public bool Attach(long accountId, int peerId)
        {
            if (accountId == 0)
            {
                throw new ArgumentException("Account id must be non-zero", nameof(accountId));
            }
            lock (_gate)
            {
                long previousAccount;
                if (_accountByPeer.TryGetValue(peerId, out previousAccount))
                {
                    if (previousAccount == accountId)
                    {
                        return false;
                    }
                    RemovePeer(previousAccount, peerId);
                }
                HashSet<int> peers;
                bool cameOnline = !_peersByAccount.TryGetValue(accountId, out peers) || peers.Count == 0;
                if (!_peersByAccount.TryGetValue(accountId, out peers))
                {
                    peers = new HashSet<int>();
                    _peersByAccount[accountId] = peers;
                }
                peers.Add(peerId);
                _accountByPeer[peerId] = accountId;
                return cameOnline;
            }
        }

        public long Detach(int peerId)
        {
            lock (_gate)
            {
                long accountId;
                if (!_accountByPeer.TryGetValue(peerId, out accountId))
                {
                    return 0;
                }
                RemovePeer(accountId, peerId);
                HashSet<int> peers;
                if (_peersByAccount.TryGetValue(accountId, out peers) && peers.Count > 0)
                {
                    return 0;
                }
                return accountId;
            }
        }

        public IReadOnlyList<int> PeersOf(long accountId)
        {
            lock (_gate)
            {
                HashSet<int> peers;
                if (!_peersByAccount.TryGetValue(accountId, out peers) || peers.Count == 0)
                {
                    return Array.Empty<int>();
                }
                return new List<int>(peers);
            }
        }

        public bool IsOnline(long accountId)
        {
            lock (_gate)
            {
                HashSet<int> peers;
                return _peersByAccount.TryGetValue(accountId, out peers) && peers.Count > 0;
            }
        }

        public int OnlinePeerCount
        {
            get
            {
                lock (_gate)
                {
                    return _accountByPeer.Count;
                }
            }
        }

        public IReadOnlyList<int> OnlinePeersExcept(int exceptPeerId)
        {
            lock (_gate)
            {
                List<int> peers = new List<int>();
                foreach (int peerId in _accountByPeer.Keys)
                {
                    if (peerId != exceptPeerId)
                    {
                        peers.Add(peerId);
                    }
                }
                return peers;
            }
        }

        private void RemovePeer(long accountId, int peerId)
        {
            _accountByPeer.Remove(peerId);
            HashSet<int> peers;
            if (!_peersByAccount.TryGetValue(accountId, out peers))
            {
                return;
            }
            peers.Remove(peerId);
            if (peers.Count == 0)
            {
                _peersByAccount.Remove(accountId);
            }
        }
    }
}
