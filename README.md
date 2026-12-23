# vlalstrike

Fork of [BS-decomp/6.1.4](https://github.com/BS-decomp/6.1.4) — the decompiled **Block Strike 6.1.4**
Unity project (Unity **2021.3.45f2**) — turned into a playable private-project build:

- **anti-cheat removed** from the client (no more `Detected / Error Value 1`, no High Ping / Server Time
  kicks, no root/Frida quit, no ban popups);
- **own backend `VLBS`**: account registration/login, server-authoritative menu (shop, skins, cases,
  stickers, rewards), server list with icons — all over one UDP port, without Photon Cloud, the old
  HTTP backend, Google Sign-In or Appodeal.

This is an unofficial community project, not an official game release.

## Status

Works now:

- Registration / login / resume with your own login and password, per-server saved session.
- Menu fully on the server: buying weapons and skins, selecting weapons and skins, stickers, cases
  (server-side RNG and transactions), ad rewards, free case, name change; the client does not store
  money or inventory locally.
- Server list (replaces the region picker): add servers as `IP:Port`, online/max players, JPEG icon
  downloaded over VLBS and cached on the device.
- Free case and ad buttons work without the Appodeal SDK.
- Target damage fix in tutorial / shooting range.

Server side is ready, client UI is not connected yet:

- friends, clans (with clan chat), global chat — protocol packets and server handlers exist.

Not moved to VLBS yet:

- game rooms and matches: the client still uses the original Photon-based room browser for
  Community/Official play.

## How the client connects

1. On start the main menu opens the **server list** (the old "region" button). With no saved servers
   the list is the only screen — you cannot leave it until you add a server.
2. **Add server**: a name (default `Сервер #N`) and an address `IP` or `IP:Port`; without a port the
   default **14883** is used. Only IPv4 addresses are accepted.
3. Selecting a saved server connects **directly over UDP** (LiteNetLib, key `VLBS`) to that address:
   `HELLO` → `WELCOME`, then the auth window: register (login + password + display name) or log in.
4. A separate token and login are stored per server (`vlbs_token_<host>_<port>`,
   `vlbs_login_<host>_<port>`). Passwords are never stored on the client. On the next launch the
   client tries `AUTH_RESUME` silently and goes straight to the menu.
5. In the server list, `DISCOVER` probes each saved server and shows `online/maxPlayers`
   (`–/–` if the server does not answer); after login the client requests the server icon.
6. On disconnect, kick or heartbeat timeout the client returns to the server list with a toast.

## VLBS protocol (v2)

Shared source: `client/Assets/Scripts/VlbsProtocol/` — the same files are compiled into the server.
Transport: LiteNetLib over UDP, default port **14883**, no separate HTTP/HTTPS traffic.

### Packet envelope (22 bytes, little-endian)

```
magic "VLBS" (4) | version u8 | type u8 | flags u16 | sessionId u64 | seq u32 | payloadLen u16 | payload
```

Payload up to 65535 bytes, strings up to 4096 bytes. Bad magic, wrong version, length mismatch or a
bad payload answer with `ERROR` (`0x7F`) or drop the packet; unknown packet types never crash the
server.

### Packet types

| Code | Name | Purpose |
| --- | --- | --- |
| `0x01` | `DISCOVER` | probe a server (nonce) |
| `0x02` | `SERVER_INFO` | name, protocol version, players, max players, rooms, features, timestamp |
| `0x10` / `0x11` | `HELLO` / `WELCOME` | session handshake (client version, client id, nonce / session id, heartbeat) |
| `0x20`–`0x23` | `AUTH_REGISTER` / `AUTH_LOGIN` / `AUTH_RESUME` / `AUTH_RESULT` | account auth; result carries token and full profile |
| `0x30` / `0x31` | `PING` / `PONG` | heartbeat every 5 s (interval comes from `WELCOME`), timeout → reconnect |
| `0x40`–`0x42` | `MENU_REQUEST` / `MENU_RESPONSE` / `PROFILE_SYNC` | menu actions, results, profile push to online peers |
| `0x50`–`0x52` | `SOCIAL_REQUEST` / `SOCIAL_RESPONSE` / `SOCIAL_SYNC` | friends, clans, invites |
| `0x60`–`0x64` | `CHAT_SEND` / `CHAT_RESULT` / `CHAT_HISTORY` / `CHAT_HISTORY_RESULT` / `CHAT_PUSH` | global chat |
| `0x70` / `0x71` | `ICON_REQUEST` / `ICON_CHUNK` | server icon in 24 KiB chunks (up to 8 MiB JPEG) |
| `0x7F` | `ERROR` | error code + message |

### Auth and menu

- Accounts live in SQLite; passwords are stored as PBKDF2-SHA256 (100 000 iterations), session tokens
  as SHA-256 only. Sessions last 30 days. Login 3–16 chars, password 6–64 chars, display name up to 32.
- `MENU_REQUEST` carries `requestId`, `action` (1–11: buy weapon, buy player skin, select weapon,
  select weapon skin, select player skin, attach sticker, remove sticker, open case, change name,
  reward ad, refresh profile), `itemId`, `subItemId`, `slot`, `extra`, `kind`, `text`.
- The response repeats `requestId`, `ok`, error code, transaction outcome and the new profile.
  Repeated `requestId` is idempotent (receipts in SQLite); every money/item change is a single
  transaction with rollback on failure. `PROFILE_SYNC` updates other online sessions when the profile
  revision changes.
- The catalog (weapons, skins, stickers, cases and pools) is generated into `server/catalog/` by
  `tools/extract_catalog.py` and validated on server start.
- Error codes `0`–`36` are listed in `VlbsErrorCode.cs` (`NotAuthenticated`, `InsufficientFunds`,
  `ItemNotFound`, `Locked`, `RateLimited`, social/clan errors, …). Requests are rate limited
  (menu 20 per 10 s per peer; chat 5 per 10 s).

## Run the server

Requirements: **.NET 10 SDK** (on Linux `server/run.sh` also picks `~/.dotnet10` if present).

```sh
cd server
./run.sh
# or with options:
./run.sh --port 14883 --db data/vlbs.db --name "VLBS Server" --max-players 100 \
         --start-money 999999 --start-gold 999999 --icon data/icon.jpg
```

- `server/run.sh` does `dotnet run --project src/Vlbs.Server/Vlbs.Server.csproj -c Release -- "$@"`.
- Defaults: UDP `14883`, database `data/vlbs.db`, max players `100`, starting currency `999999`
  silver / `999999` gold.
- Open the UDP port on the host firewall, e.g. `sudo ufw allow 14883/udp`; for internet play forward
  the same UDP port on the router.
- New accounts are created in a single transaction: starting money/gold, starting weapon set and
  starter inventory. Existing accounts get the missing starter items backfilled on start.
- Server icon: put a JPEG at `data/icon.jpg` (or pass `--icon`); optional, up to 8 MiB.
- Catalog: `catalog/catalog.json` and `catalog/badwords.txt`; regenerate with
  `python3 tools/extract_catalog.py` (needs Python 3, no extra packages).
- Tests: `dotnet test server/Vlbs.sln -c Release` (unit + real-UDP integration tests).

## Build the client

Requirements: Unity **2021.3.45f2** with Android Build Support (SDK/NDK/JDK are taken from the Unity
Android module; override with `ANDROID_SDK_ROOT`, `ANDROID_NDK_ROOT`, `JAVA_HOME`), or set `UNITY` to
the Unity executable.

```sh
./build-all.sh check     # compile check, logs in build/logs/
./build-all.sh android   # build/vlalStrike-6.1.4-0.0.1.apk (ARMv7 + ARM64, IL2CPP)
./build-all.sh linux     # build/linux64/vlalStrike.x86_64
./build-all.sh windows   # build/windows64/vlalStrike.exe (Mono on a Linux host)
./build-all.sh all
```

Product `vlalStrike 6.1.4`, package `com.byvlal.vlalstrike614`, version `0.0.1`. The first Android
build imports the Unity project and takes several minutes. Keep the Unity editor closed while
building from the CLI.

## Repository layout

| Path | Contents |
| --- | --- |
| `client/` | Unity project: scenes, scripts, shaders, NGUI menus, VLBS client (`VlbsClient*.cs`, `VlbsServerFlow.cs`, `AuthPanel.cs`, `AddServerPanel.cs`) and protocol (`Assets/Scripts/VlbsProtocol/`). |
| `server/` | VLBS server (`src/Vlbs.Server/`), tests (`src/Vlbs.Tests/`), catalog, `run.sh`. See `server/README.md`. |
| `tools/` | Catalog extraction (`extract_catalog.py`, `unity_asset.py`) and Unity environment helper. |
| `docs/` | Upstream technical notes about the 6.1.4 recovery (scenes, shaders, lightmaps, scripts). |
| `original/` | Original APK/export references from the upstream fork. |
| `build-all.sh` | Unity build entry point (`BSBuild` editor methods). |

## What was changed in the client from upstream

- Anti-cheat removed: `CodeStage` detectors, `MonoBehaviour403` (`Detected / Error Value 1`),
  `MonoBehaviour164` (High Ping / Server Time / room property kicks), root/Frida quit paths, ban
  reaction quits and dead helper methods (`Crypto*` callbacks, `Class317`/`MonoBehaviour379` exit).
- Damage fix: targets in the tutorial and shooting range carry the `PaintObject` tag at runtime and
  are resolved by `MonoBehaviour150`/`MonoBehaviour325` components instead of tag-only dispatch.
- Network: `MonoBehaviour047` (account/menu HTTP) and the menu screens call the VLBS client; the
  server list replaces the region picker; auth window and add-server window are NGUI panels built in
  the style of existing windows with localization keys in `Resources/Localization.txt`.
- Ads: Appodeal SDK and its bridge classes are not called; ad reward and free case go straight to
  VLBS menu actions.

## Rights

Based on [BS-decomp/6.1.4](https://github.com/BS-decomp/6.1.4). Project code is distributed under
GPL-3.0 (`LICENSE`). Block Strike and its original content belong to Rexet Studio and their
respective rights holders; the GPL does not relicense the original game, APK or third-party assets.
