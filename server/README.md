# VLBS Server

Свой сервер Block Strike 6.1.4 (этап 1: поиск в LAN, регистрация/вход по логину и паролю).

## Запуск

Требуется .NET 10 SDK. На ПК установлен в `~/.dotnet10`.

```sh
./run.sh
./run.sh --port 14883 --db data/vlbs.db --name "VLBS Server" --max-players 64
```

Откроется UDP-порт 14883 (пробросьте его на роутере для игры по интернету).
Аккаунты и сессии хранятся в SQLite (`data/vlbs.db`), пароли — PBKDF2-SHA256 (100 000 итераций),
токены сессий — только в виде SHA-256.

## Тесты

```sh
dotnet test
```

## Протокол

`client/Assets/Scripts/VlbsProtocol` (общие файлы, подключаются в проект).
Заголовок 22 байта: `VLBS | version u8 | type u8 | flags u16 | sessionId u64 | seq u32 | payloadLen u16`,
little-endian. Типы пакетов и коды ошибок — `VlbsPacketType`, `VlbsErrorCode`.

Поиск: клиент шлёт broadcast `DISCOVER {nonce}`, сервер отвечает `SERVER_INFO`.
Подключение: `HELLO {clientVersion, clientId, nonce}` → `WELCOME {sessionId, serverName, serverTime, maxPlayers, heartbeatMs}`.
Аккаунт: `AUTH_REGISTER`, `AUTH_LOGIN`, `AUTH_RESUME` → `AUTH_RESULT`.
Пульс: `PING` → `PONG`. Ошибки: `ERROR`.
