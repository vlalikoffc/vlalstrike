#!/usr/bin/env bash
# Экспорт всех 70 карт клиента в BSMAP001 + manifest.json + map-variants.json.
# Запуск из корня репозитория: tools/unity-map-exporter/export.sh [куда_писать]
# По умолчанию пишет в server/maps (относительно корня client/).
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "$ROOT"

UNITY="${UNITY:-$HOME/Unity/Hub/Editor/2021.3.45f2/Editor/Unity}"
if [ ! -x "$UNITY" ]; then
    echo "Unity 2021.3.45f2 не найдена: $UNITY" >&2
    exit 1
fi

if [ -f tools/unity_env.sh ]; then
    LD_LIBRARY_PATH="${LD_LIBRARY_PATH:-}"
    export LD_LIBRARY_PATH
    eval "$(tools/unity_env.sh)"
fi

OUT="${1:-../server/maps}"
LOG="${MAP_EXPORT_LOG:-/tmp/map-export.log}"

set +e
"$UNITY" -batchmode -nographics -projectPath client \
    -executeMethod MapExporterMenu.ExportBatch \
    -bsmapOut "$OUT" \
    -logFile "$LOG"
STATUS=$?
set -e

echo "Unity завершилась с кодом $STATUS, лог: $LOG"
exit "$STATUS"
