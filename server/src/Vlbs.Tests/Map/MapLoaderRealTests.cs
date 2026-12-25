using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapLoaderRealTests
    {
        [Fact]
        public void Load_RealMaps_AllParseAndMatchManifestBaseline()
        {
            string mapsDirectory = MapRealSupport.MapsDirectory;
            MapManifest manifest = MapManifestLoader.LoadFromDirectory(mapsDirectory);
            Assert.Equal(MapRealSupport.BaselineMaps, manifest.Maps.Count);
            HashSet<string> sceneNames = new HashSet<string>(StringComparer.Ordinal);
            MapStatistics total = new MapStatistics();

            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                MapManifestEntry entry = manifest.Maps[i];
                Assert.False(string.IsNullOrWhiteSpace(entry.Id));
                Assert.True(sceneNames.Add(entry.Name), "Повторяется сцена " + entry.Name);
                string path = Path.Combine(mapsDirectory, entry.File);
                Assert.True(File.Exists(path), "Нет файла карты " + path);
                MapDocument document = MapLoader.Load(path, entry);

                Assert.Equal(entry.Name, document.SceneName);
                Assert.Equal(entry.Modes, document.Meta.Modes);
                Assert.Equal(entry.SizeBytes, new FileInfo(path).Length);
                Assert.Equal(entry.FileSha256, MapTestSupport.Hex(SHA256.HashData(File.ReadAllBytes(path))), true);
                Assert.Equal(entry.SceneSha256, MapTestSupport.Hex(document.SceneSha256), true);
                Assert.Equal(entry.PayloadSha256, MapTestSupport.Hex(document.PayloadSha256), true);
                Assert.Null(entry.Counts.FindMismatch(document.Statistics));
                MapTestSupport.AddStatistics(total, document.Statistics);
            }

            Assert.Equal(MapRealSupport.BaselineMaps, sceneNames.Count);
            MapRealSupport.AssertBaselineStatistics(total);
            Assert.Null(manifest.Totals.FindMismatch(total));
            MapRealSupport.AssertBaselineCounts(manifest.Totals);
        }

        [Fact]
        public void Load_RealMaps_CorruptedOrMismatchedFilesAreRejected()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapManifestEntry[] selected =
            {
                MapRealSupport.RequireMap(manifest, "Dust"),
                MapRealSupport.RequireMap(manifest, "Office"),
                MapRealSupport.RequireMap(manifest, "50Traps")
            };
            string mapsDirectory = MapRealSupport.MapsDirectory;
            for (int i = 0; i < selected.Length; i++)
            {
                MapManifestEntry entry = selected[i];
                byte[] original = File.ReadAllBytes(Path.Combine(mapsDirectory, entry.File));
                AssertRealDamagedFilesRejected(entry, original);
            }
            AssertRealManifestMismatchesRejected(selected[0]);
        }

        [Fact]
        public void Load_RealMaps_RepeatedLoadsAreDeterministic()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapManifestEntry entry = MapRealSupport.RequireMap(manifest, "Dust");
            string path = Path.Combine(MapRealSupport.MapsDirectory, entry.File);

            MapDocument first = MapLoader.Load(path, entry);
            MapDocument second = MapLoader.Load(path, entry);

            Assert.NotSame(first, second);
            Assert.Equal(MapRealSupport.Snapshot(first), MapRealSupport.Snapshot(second));
        }

        private static void AssertRealDamagedFilesRejected(MapManifestEntry entry, byte[] original)
        {
            using TempDirectory directory = new TempDirectory();

            byte[] flipped = (byte[])original.Clone();
            flipped[flipped.Length - 1] ^= 0xFF;
            string flippedPath = directory.WriteFile("flipped.bsmap", flipped);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(flippedPath, entry));

            byte[] truncated = MapTestSupport.Slice(original, 0, original.Length - 10);
            string truncatedPath = directory.WriteFile("truncated.bsmap", truncated);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(truncatedPath, entry),
                "fileSize в заголовке", 32);

            byte[] appended = new byte[original.Length + 1];
            Buffer.BlockCopy(original, 0, appended, 0, original.Length);
            appended[original.Length] = 7;
            string appendedPath = directory.WriteFile("appended.bsmap", appended);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(appendedPath, entry),
                "fileSize в заголовке", 32);

            byte[] garbage = new byte[original.Length];
            for (int i = 0; i < garbage.Length; i++)
            {
                garbage[i] = 0xAB;
            }
            string garbagePath = directory.WriteFile("garbage.bsmap", garbage);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(garbagePath, entry),
                "неверная сигнатура", 0);

            byte[] brokenPayload = (byte[])original.Clone();
            brokenPayload[128 + (brokenPayload.Length - 128) / 2] ^= 0x55;
            string brokenPath = directory.WriteFile("broken.bsmap", brokenPayload);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(brokenPath, entry));
        }

        private static void AssertRealManifestMismatchesRejected(MapManifestEntry entry)
        {
            using TempDirectory directory = new TempDirectory();
            string path = Path.Combine(MapRealSupport.MapsDirectory, entry.File);

            MapManifestEntry wrongName = MapRealSupport.CloneEntry(entry);
            wrongName.Name = "Несуществующая сцена";
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(path, wrongName),
                "имя сцены в META", 0);

            MapManifestEntry wrongSize = MapRealSupport.CloneEntry(entry);
            wrongSize.SizeBytes = entry.SizeBytes + 1;
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(path, wrongSize),
                "размер файла", 0);

            MapManifestEntry wrongFileSha = MapRealSupport.CloneEntry(entry);
            wrongFileSha.FileSha256 = new string('0', 64);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(path, wrongFileSha),
                "fileSha256 не совпадает с manifest.json", 0);

            MapManifestEntry wrongSceneSha = MapRealSupport.CloneEntry(entry);
            wrongSceneSha.SceneSha256 = new string('0', 64);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(path, wrongSceneSha),
                "sceneSha256 не совпадает", 40);

            MapManifestEntry wrongPayloadSha = MapRealSupport.CloneEntry(entry);
            wrongPayloadSha.PayloadSha256 = new string('0', 64);
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(path, wrongPayloadSha),
                "payloadSha256 не совпадает", 72);

            MapManifestEntry wrongCounts = MapRealSupport.CloneEntry(entry);
            wrongCounts.Counts.GameObjects++;
            MapTestSupport.ExpectFormatError(() => MapLoader.Load(path, wrongCounts),
                "счётчики карты " + entry.Id + " не совпадают с manifest.json", 0);
        }
    }
}
