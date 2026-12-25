using System;
using Vlbs.Server.Map;

namespace Vlbs.Tests
{
    internal static class SpawnTestSupport
    {
        public static MapManifestEntry RequireMapById(MapManifest manifest, string id)
        {
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                if (manifest.Maps[i].Id == id)
                {
                    return manifest.Maps[i];
                }
            }
            throw new InvalidOperationException("В manifest.json нет карты с id " + id);
        }

        public static MapDocument BuildSyntheticMap(string sceneName, float posX, float posY, float posZ, bool randomValid)
        {
            MapDocument document = new MapDocument();
            document.Meta = new MapMeta { SceneName = sceneName };
            MapSpawnManager manager = new MapSpawnManager
            {
                BluePointId = 1,
                RedPointId = 2,
                StaticPointId = 3,
                RandomPointIds = new[] { 4, 5 }
            };
            document.SpawnManagers = new[] { manager };
            document.SpawnPoints = new[]
            {
                BuildPoint(1, 1, 0, posX, posY, posZ, 3f, 1f),
                BuildPoint(2, 2, 0, 10f, 2f, -4f, 3f, 1f),
                BuildPoint(3, 3, 0, 10f, 2f, -4f, 3f, 1f),
                randomValid ? BuildPoint(4, 4, 1, 20f, 2f, 20f, 1f, 1f) : BuildPoint(4, 4, 1, 0f, 0f, 0f, 1f, 1f),
                randomValid ? BuildPoint(5, 4, 2, 30f, 2f, 30f, 1f, 1f) : BuildPoint(5, 4, 2, 0f, 0f, 0f, 1f, 1f)
            };
            return document;
        }

        private static MapSpawnPoint BuildPoint(int id, int role, int randomIndex, float x, float y, float z, float scaleX, float scaleZ)
        {
            bool zero = x == 0f && y == 0f && z == 0f;
            MapSpawnPoint point = new MapSpawnPoint
            {
                Id = id,
                Role = role,
                RandomIndex = randomIndex,
                WorldPosition = new MapVector3(x, y, z),
                WorldRotation = MapQuaternion.Identity,
                EulerAngles = new MapVector3(0f, 90f, 0f),
                LocalScale = new MapVector3(scaleX, 1f, scaleZ),
                Flags = MapSpawnPointFlags.ActiveInHierarchy | (zero ? MapSpawnPointFlags.None : MapSpawnPointFlags.PositionFinite),
                Problems = zero ? MapSpawnProblem.ZeroPosition : MapSpawnProblem.None
            };
            return point;
        }
    }
}
