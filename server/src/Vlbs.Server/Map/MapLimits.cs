namespace Vlbs.Server.Map
{
    internal static class MapLimits
    {
        public const int MaxFileBytes = 32 * 1024 * 1024;
        public const int MaxPayloadBytes = 64 * 1024 * 1024;
        public const int MaxSections = 64;
        public const int MaxStringCount = 1_000_000;
        public const int MaxStringBytes = 65536;

        public const int MaxGameObjects = 500_000;
        public const int MaxBoxColliders = 500_000;
        public const int MaxMeshes = 100_000;
        public const int MaxMeshVertices = 2_000_000;
        public const int MaxMeshIndices = 6_000_000;
        public const int MaxMeshColliders = 500_000;
        public const int MaxRigidbodies = 100_000;
        public const int MaxComponents = 500_000;
        public const int MaxFieldBlobBytes = 4 * 1024 * 1024;
        public const int MaxFieldsPerComponent = 4096;
        public const int MaxStructFields = 4096;
        public const int MaxArrayItems = 1_000_000;
        public const int MaxTlvDepth = 32;
        public const int MaxValuesPerBlob = 1_000_000;

        public const int MaxModeObjects = 100_000;
        public const int MaxModeChildObjects = 100_000;
        public const int MaxModeReferences = 1024;
        public const int MaxSpawnManagers = 16;
        public const int MaxSpawnPoints = 100_000;
        public const int MaxEventCalls = 1_000_000;
        public const int MaxUnityEventCalls = 100_000;
    }
}
