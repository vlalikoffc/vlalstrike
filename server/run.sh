#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"
export DOTNET_CLI_TELEMETRY_OPTOUT=1

if [ -x "$HOME/.dotnet10/dotnet" ]; then
    export DOTNET_ROOT="$HOME/.dotnet10"
    export PATH="$HOME/.dotnet10:$PATH"
fi

exec dotnet run --project src/Vlbs.Server/Vlbs.Server.csproj -c Release -- "$@"
