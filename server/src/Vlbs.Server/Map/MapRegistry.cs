using System;
using System.Collections.Generic;
using System.IO;

namespace Vlbs.Server.Map
{
    public sealed class MapRegistry
    {
        private static readonly Lazy<MapRegistry> SharedInstance =
            new Lazy<MapRegistry>(() => new MapRegistry(FindMapsDirectory(AppContext.BaseDirectory)));

        private readonly string _mapsDirectory;
        private readonly MapManifest _manifest;
        private readonly Dictionary<string, MapManifestEntry> _entriesById =
            new Dictionary<string, MapManifestEntry>(StringComparer.Ordinal);
        private readonly Dictionary<string, MapManifestEntry> _entriesByName =
            new Dictionary<string, MapManifestEntry>(StringComparer.Ordinal);
        private readonly Dictionary<string, LoadedMap> _loaded =
            new Dictionary<string, LoadedMap>(StringComparer.Ordinal);
        private readonly object _gate = new object();

        public MapRegistry(string mapsDirectory)
        {
            if (string.IsNullOrWhiteSpace(mapsDirectory))
            {
                throw new ArgumentException("Не указана папка карт", nameof(mapsDirectory));
            }
            _mapsDirectory = Path.GetFullPath(mapsDirectory);
            _manifest = MapManifestLoader.LoadFromDirectory(_mapsDirectory);
            for (int i = 0; i < _manifest.Maps.Count; i++)
            {
                MapManifestEntry entry = _manifest.Maps[i];
                ValidateEntryFile(entry);
                _entriesById[entry.Id] = entry;
                _entriesByName[entry.Name] = entry;
            }
            ValidateKeysDoNotCollide();
        }

        public static MapRegistry Shared => SharedInstance.Value;

        public string MapsDirectory => _mapsDirectory;

        public MapManifest Manifest => _manifest;

        public int Count => _manifest.Maps.Count;

        public IReadOnlyList<MapManifestEntry> Entries => _manifest.Maps;

        public static string FindMapsDirectory(string startDirectory)
        {
            DirectoryInfo directory = new DirectoryInfo(startDirectory);
            for (int depth = 0; depth < 12 && directory != null; depth++)
            {
                string candidate = Path.Combine(directory.FullName, "server", "maps");
                if (File.Exists(Path.Combine(candidate, "manifest.json")))
                {
                    return candidate;
                }
                directory = directory.Parent;
            }
            throw new DirectoryNotFoundException(
                "Не найдена папка server/maps с manifest.json от " + startDirectory);
        }

        public MapDocument Get(string idOrSceneName)
        {
            MapManifestEntry entry = Resolve(idOrSceneName);
            lock (_gate)
            {
                return GetOrLoad(entry).Document;
            }
        }

        public MapDocument GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Не указан id карты", nameof(id));
            }
            MapManifestEntry entry;
            if (!_entriesById.TryGetValue(id, out entry))
            {
                throw new KeyNotFoundException("Карта с id '" + id + "' не найдена в manifest.json");
            }
            lock (_gate)
            {
                return GetOrLoad(entry).Document;
            }
        }

        public bool Contains(string idOrSceneName)
        {
            return idOrSceneName != null
                && (_entriesById.ContainsKey(idOrSceneName) || _entriesByName.ContainsKey(idOrSceneName));
        }

        public MapCollisionGeometry GetGeometry(string idOrSceneName)
        {
            MapManifestEntry entry = Resolve(idOrSceneName);
            lock (_gate)
            {
                LoadedMap loaded = GetOrLoad(entry);
                if (loaded.Geometry == null)
                {
                    loaded.Geometry = MapGeometryBuilder.Build(loaded.Document);
                }
                return loaded.Geometry;
            }
        }

        public IReadOnlyList<MapDocument> LoadAll()
        {
            List<MapDocument> documents = new List<MapDocument>(_manifest.Maps.Count);
            lock (_gate)
            {
                for (int i = 0; i < _manifest.Maps.Count; i++)
                {
                    documents.Add(GetOrLoad(_manifest.Maps[i]).Document);
                }
            }
            return documents;
        }

        private MapManifestEntry Resolve(string idOrSceneName)
        {
            if (string.IsNullOrWhiteSpace(idOrSceneName))
            {
                throw new ArgumentException("Не указана карта", nameof(idOrSceneName));
            }
            MapManifestEntry entry;
            if (_entriesById.TryGetValue(idOrSceneName, out entry))
            {
                return entry;
            }
            if (_entriesByName.TryGetValue(idOrSceneName, out entry))
            {
                return entry;
            }
            throw new KeyNotFoundException(
                "Карта '" + idOrSceneName + "' не найдена в manifest.json (" + _mapsDirectory + ")");
        }

        private LoadedMap GetOrLoad(MapManifestEntry entry)
        {
            LoadedMap loaded;
            if (_loaded.TryGetValue(entry.Id, out loaded))
            {
                return loaded;
            }
            string path = Path.Combine(_mapsDirectory, entry.File);
            MapDocument document = MapLoader.Load(path, entry);
            loaded = new LoadedMap();
            loaded.Document = document;
            _loaded[entry.Id] = loaded;
            return loaded;
        }

        private void ValidateEntryFile(MapManifestEntry entry)
        {
            if (Path.IsPathRooted(entry.File) || entry.File != Path.GetFileName(entry.File))
            {
                throw new MapFormatException(
                    "недопустимый путь файла карты в manifest.json: " + entry.File, _mapsDirectory);
            }
            string path = Path.Combine(_mapsDirectory, entry.File);
            if (!File.Exists(path))
            {
                throw new MapFormatException(
                    "файл карты " + entry.Id + " из manifest.json отсутствует: " + path, path);
            }
        }

        private void ValidateKeysDoNotCollide()
        {
            for (int i = 0; i < _manifest.Maps.Count; i++)
            {
                MapManifestEntry entry = _manifest.Maps[i];
                MapManifestEntry byOppositeKey;
                if (_entriesByName.TryGetValue(entry.Id, out byOppositeKey) && byOppositeKey != entry)
                {
                    throw new MapFormatException(
                        "id карты '" + entry.Id + "' совпадает с именем сцены другой карты", _mapsDirectory);
                }
                if (_entriesById.TryGetValue(entry.Name, out byOppositeKey) && byOppositeKey != entry)
                {
                    throw new MapFormatException(
                        "имя сцены '" + entry.Name + "' совпадает с id другой карты", _mapsDirectory);
                }
            }
        }

        private sealed class LoadedMap
        {
            public MapDocument Document;
            public MapCollisionGeometry Geometry;
        }
    }
}
