using System;
using System.Collections.Generic;
using Vlbs.Server.Match;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    internal static class MatchTestRooms
    {
        public const string DefaultMapId = "factory";

        public static MapDocument LoadMap(string mapId)
        {
            MapManifestEntry entry = RequireEntry(mapId);
            return MapRealSupport.LoadMap(MapRealSupport.LoadManifest(), entry);
        }

        public static MatchRoom Create(uint seed, int roundSeconds = 60, int graceSeconds = 30,
            string mapId = DefaultMapId, int roomId = 1)
        {
            MapManifestEntry entry = RequireEntry(mapId);
            MapDocument map = MapRealSupport.LoadMap(MapRealSupport.LoadManifest(), entry);
            MatchConfig config = new MatchConfig
            {
                RoomId = roomId,
                Mode = 1,
                MapId = entry.Id,
                MapHash = entry.FileSha256,
                TickRate = MatchConfig.DefaultTickRate,
                Seed = seed,
                MaxPlayers = 4,
                RoundsToWin = 3,
                RoundSeconds = roundSeconds,
                OfflineGraceSeconds = graceSeconds
            };
            return MatchLifecycle.Create(config, map);
        }

        public static MatchRoom CreateStarted(uint seed, int actors = 2, int roundSeconds = 60,
            int graceSeconds = 30, int roomId = 1)
        {
            MatchRoom room = Create(seed, roundSeconds, graceSeconds, DefaultMapId, roomId);
            for (int i = 0; i < actors; i++)
            {
                Team team = i % 2 == 0 ? Team.Blue : Team.Red;
                LifecycleResult joined = MatchLifecycle.Join(room, 1000 + i, team);
                Assert.True(joined.Success, "Join не удался: " + joined.Error);
            }
            LifecycleResult started = MatchLifecycle.Start(room);
            Assert.True(started.Success, "Start не удался: " + started.Error + " / " + started.SpawnIssues);
            return room;
        }

        public static MatchInput Input(uint seq, float moveX, float moveZ, float yaw, float pitch, uint buttons, byte slot = 0)
        {
            MatchInput input = new MatchInput();
            input.InputSeq = seq;
            input.ClientTick = seq;
            input.MoveX = moveX;
            input.MoveZ = moveZ;
            input.Yaw = yaw;
            input.Pitch = pitch;
            input.Buttons = buttons;
            input.Slot = slot;
            return input;
        }

        public static List<OutboxItem> DrainEvents(MatchRoom room)
        {
            List<OutboxItem> events = new List<OutboxItem>();
            OutboxItem item;
            while (room.Outbox.TryReadReliable(out item))
            {
                events.Add(item);
            }
            while (room.Outbox.TryReadSequenced(out item))
            {
                events.Add(item);
            }
            return events;
        }

        private static MapManifestEntry RequireEntry(string mapId)
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                if (manifest.Maps[i].Id == mapId)
                {
                    return manifest.Maps[i];
                }
            }
            throw new InvalidOperationException("В manifest.json нет карты " + mapId);
        }
    }
}
