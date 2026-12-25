# Экспортёр карт Block Strike 6.1.4 (BSMAP001)

Editor-скрипты Unity 2021.3.45f2 из `client/Assets/Editor/MapExporter/` проходят по всем 70 сценам
`client/Assets/Levels/Maps/**/*.unity` и собирают `server/maps/`:

- `<id>.bsmap` — бинарник карты по канону [`FORMAT.md`](FORMAT.md) (BSMAP001);
- `manifest.json` — список карт, хэши, счётчики, режимы, Mode Object-обёртки, флаги/предупреждения;
- `map-variants.json` — режимы из расшифрованного `SceneManager.txt`, какие карты в них играются,
  отсутствующие/неиспользуемые сцены, аудит «режим × карта», спавны и аномалии.

Сцены и клиент не меняются: экспорт только читает их через Unity Editor API.

## Запуск

Из корня репозитория на машине с Unity 2021.3.45f2:

```sh
tools/unity-map-exporter/export.sh          # пишет в server/maps
tools/unity-map-exporter/export.sh ../server/maps
```

Скрипт сам подключает `tools/unity_env.sh` (совместимость библиотек на новых дистрибутивах),
запускает Unity в batchmode без графики и печатает код возврата и путь к логу
(`/tmp/map-export.log`, переопределяется `MAP_EXPORT_LOG`).

Вручную:

```sh
eval "$(tools/unity_env.sh)"
~/Unity/Hub/Editor/2021.3.45f2/Editor/Unity -batchmode -nographics \
    -projectPath client -executeMethod MapExporterMenu.ExportBatch \
    -bsmapOut ../server/maps -logFile /tmp/map-export.log
```

В интерактивном Unity Editor то же самое доступно через меню `Tools → Map Exporter → Export All Maps`.

Аргумент `-bsmapOut` необязателен (по умолчанию `../server/maps` относительно корня `client/`).
Перед записью старые `*.bsmap` в целевой папке удаляются, чтобы не оставались файлы от прошлых версий.

## Что делает экспорт

1. Находит сцены `Assets/Levels/Maps` через `AssetDatabase`, сортирует по пути, требует ровно 70 сцен.
2. Расшифровывает `Assets/Resources/others/SceneManager.txt` внутри Editor (ключ не логируется и
   никуда не сохраняется), берёт для каждой карты список GameMode по имени сцены.
3. Открывает каждую сцену, собирает иерархию (без UI-слоя 21), Box/MeshCollider, пул мешей,
   Rigidbody, MonoBehaviour с TLV-полями и UnityEvent-вызовами, Mode Object-обёртки
   (`MonoBehaviour177/233/056/355`), спавны (`MonoBehaviour044` и все `MonoBehaviour251`).
4. Считает аномалии (`MeshMissing`, нулевые/совпадающие спавны, отсутствие нужной обёртки и т.д.),
   пишет их в `flags`/`warnings` карты и в `anomalies` вариантов, ничего не исправляя в данных.
5. Кодирует BSMAP001 (payload сжат raw DEFLATE), пишет `manifest.json` и `map-variants.json`,
   сверяет суммарные счётчики с эталоном разведки и при расхождении завершается с ошибкой.

Файлы детерминированы: без времени генерации, абсолютных путей и секретов; в `map-variants.json`
только результат расшифровки `SceneManager.txt`.

## Устройство кода (`client/Assets/Editor/MapExporter/`)

- `MapExporterMenu.cs` — точка входа `ExportBatch` (batchmode) и пункт меню.
- `MapExporterRunner.cs` — обход сцен, сборка, запись файлов и сверка итогов.
- `MapExporterScene.cs`, `MapExporterColliders.cs`, `MapExporterMeshes.cs`,
  `MapExporterComponents.cs`, `MapExporterFields.cs`, `MapExporterModeObjects.cs`,
  `MapExporterSpawns.cs` — сбор данных сцены.
- `MapExporterChecks.cs` — аномалии, счётчики, сверка с эталоном.
- `MapExporterModes.cs` — расшифровка `SceneManager.txt` и сопоставление имён сцен.
- `MapExporterJson.cs`, `MapExporterVariantsJson.cs`, `MapJsonWriter.cs`, `MapMiniJson.cs`,
  `MapExporterModes.cs` — `manifest.json`, `map-variants.json`, `META`.
- `MapBinaryEncoder.cs`, `MapTlv.cs`, `MapBuf.cs`, `MapStringPool.cs`, `MapRefResolver.cs`,
  `MapLocalId.cs`, `MapScripts.cs`, `MapData.cs`, `MapSha256.cs` — бинарный формат BSMAP001.
