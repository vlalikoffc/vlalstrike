# vlalStrike

Приватный сервер по **Block Strike 6.1.4** со своим протоколом VLBS вместо Photon и старого бэкенда.
Клиент — форк декомпилированного [BS-decomp/6.1.4](https://github.com/BS-decomp/6.1.4) под Unity 2021.3.45f2,
античит вырезан. Клиент и сервер говорят по VLBS поверх UDP (порт 14883), исходники протокола общие —
`client/Assets/Scripts/VlbsProtocol/`.

![Главное меню](docs/screens/menu.jpg)

## Как подключиться

Не нужно вписывать IP в проект и пересобирать клиент. В игре открываешь список серверов, жмёшь
«Добавить» и вводишь название и `IP:порт` (без порта подставится 14883). В строке видно
`онлайн/лимит` и иконку сервера.

![Список серверов](docs/screens/server-list.jpg)

Дальше регистрация или вход по логину и паролю. Вход запоминается отдельно для каждого сервера,
при следующем запуске игра заходит сама. Кикнули или пропала связь — снова список серверов.

## Что на сервере

Аккаунт, деньги и инвентарь лежат на сервере: покупки, выбор оружия и скинов, наклейки, кейсы,
награда за рекламу, бесплатный кейс, смена ника. Клиент сам ничего не начисляет.

Пример дропа из кейса:

![Gut knife | Insanity из кейса](docs/screens/case.jpg)

И в бою:

![Стрельбище](docs/screens/range.jpg)

## Свой сервер

Нужен .NET 10 SDK.

```sh
cd server
./run.sh
# со своими опциями:
./run.sh --port 14883 --db data/vlbs.db --name "VLBS Server" --max-players 100 \
         --start-money 999999 --start-gold 999999 --icon data/icon.jpg
```

Открой UDP 14883 на фаерволе (`sudo ufw allow 14883/udp`), для игры через интернет — проброс порта
на роутере. Иконка сервера — `data/icon.jpg`. Каталог и бан-лист слов — в `server/catalog/`.
Тесты: `dotnet test server/Vlbs.sln -c Release`. Подробнее — `server/README.md`.

## Сборка клиента

Нужна Unity 2021.3.45f2 (для APK — Android Build Support); путь можно задать через `UNITY=...`.

```sh
./build-all.sh android   # build/vlalStrike-6.1.4-0.0.1.apk
./build-all.sh linux
./build-all.sh windows
./build-all.sh check
```

## Структура

| Путь | Что там |
| --- | --- |
| `client/` | Unity-проект, клиент VLBS (`VlbsClient*.cs`, `VlbsServerFlow.cs`, `AuthPanel.cs`, `AddServerPanel.cs`) |
| `server/` | Сервер VLBS (.NET 10), тесты, каталог |
| `tools/` | Извлечение каталога из сцен |
| `docs/` | Скриншоты и технические заметки |
| `original/` | Исходный APK и материалы из форка BS-decomp |
| `build-all.sh` | Сборка клиента |

## Права

Код проекта — GPL-3.0 (`LICENSE`). Block Strike и оригинальный контент принадлежат Rexet Studio;
GPL не перелицензирует игру, APK и чужие ассеты. Основа —
[BS-decomp/6.1.4](https://github.com/BS-decomp/6.1.4).
