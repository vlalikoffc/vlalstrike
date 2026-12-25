#!/usr/bin/env python3
"""Собирает серверный каталог предметов из ассетов клиента (только чтение клиента).

Пишет server/catalog/catalog.json и копирует BadWords.txt в server/catalog/badwords.txt.
--check сверяет счётчики, пулы и известные цены и падает (exit 1) при расхождении.
"""

import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from unity_asset import (  # noqa: E402  (модуль лежит рядом, в tools/)
    ExtractError, crypto_bool, crypto_int, plain_int, plain_text, read_component)

ROOT = Path(__file__).resolve().parent.parent
GAME_SETTINGS = ROOT / "client/Assets/Resources/others/GameSettings.asset"
STICKERS_PREFAB = ROOT / "client/Assets/Resources/others/StickersManager.prefab"
MENU_SCENE = ROOT / "client/Assets/Levels/Menu.unity"
BAD_WORDS = ROOT / "client/Assets/Resources/others/BadWords.txt"
WEAPONS_PREFABS = ROOT / "client/Assets/Resources/prefabs/weapons"
CATALOG_OUT = ROOT / "server/catalog/catalog.json"
BAD_WORDS_OUT = ROOT / "server/catalog/badwords.txt"

# Решения Влала и клиентские константы: +50 серебра / +1 золото (MonoBehaviour277),
# ник бесплатно раз в час, Free-кейс "gold" даёт +2 золота (Class050.Method01441).
STARTER_MONEY = 999999
STARTER_GOLD = 999999
NAME_CHANGE_PRICE_GOLD = 0
NAME_CHANGE_COOLDOWN_SECONDS = 3600
AD_SILVER = 50
AD_GOLD = 1
AD_COOLDOWN_SECONDS = 10
FREE_CASE_GOLD_REWARD = 2
MONEY_CHANCE_PERCENT = 50
SECRET_POOL_QUALITY = 5
WEAPON_TYPES = {"1": "Knife", "2": "Pistol", "3": "Rifle"}


# --- сборка каталога ---

def extract_sticker_slots(weapon_id):
    # Слоты наклеек заданы в FPS-префабе (MonoBehaviour068.arrayOfMonoBehaviour162_7) — по нему работает клиент.
    folder_pattern = f"{weapon_id}-*"
    folders = [path for path in sorted(WEAPONS_PREFABS.glob(folder_pattern)) if path.is_dir()]
    if len(folders) != 1:
        raise ExtractError(f"weapons[{weapon_id}]: ожидалась одна папка {folder_pattern}, найдено {len(folders)}")
    hits = []
    for prefab in sorted(folders[0].glob("*.prefab")):
        text = prefab.read_text(encoding="utf-8-sig", errors="replace")
        if "arrayOfMonoBehaviour162_7:" not in text:
            continue
        component = read_component(prefab, "arrayOfMonoBehaviour162_7:")
        slots = component.get("arrayOfMonoBehaviour162_7")
        if not isinstance(slots, list):
            raise ExtractError(f"weapons[{weapon_id}]: в {prefab.name} битое поле arrayOfMonoBehaviour162_7")
        hits.append(len(slots))
    if len(hits) != 1:
        raise ExtractError(f"weapons[{weapon_id}]: ожидался один FPS-префаб с arrayOfMonoBehaviour162_7, найдено {len(hits)}")
    return hits[0]


def extract_weapons_and_skins(settings):
    weapons_raw, store_raw = settings.get("Weapons"), settings.get("WeaponsStore")
    if not isinstance(weapons_raw, list) or not isinstance(store_raw, list):
        raise ExtractError("GameSettings: нет списков Weapons/WeaponsStore")
    if len(weapons_raw) != len(store_raw):
        raise ExtractError(f"GameSettings: Weapons={len(weapons_raw)} != WeaponsStore={len(store_raw)}")

    weapons, skins, skin_details = [], [], []
    for index, (weapon, store) in enumerate(zip(weapons_raw, store_raw)):
        where = f"Weapons[{index}]"
        weapon_id = crypto_int(weapon.get("ID"), where + ".ID")
        type_code = str(weapon.get("Type"))
        if type_code not in WEAPON_TYPES:
            raise ExtractError(f"{where}.Type: неизвестный тип {type_code!r}")
        weapons.append({
            "id": weapon_id, "type": WEAPON_TYPES[type_code],
            "lock": crypto_bool(weapon.get("Lock"), where + ".Lock"),
            "secret": crypto_bool(weapon.get("Secret"), where + ".Secret"),
            "stickerSlots": extract_sticker_slots(weapon_id),
            "price": crypto_int(store.get("Price"), where + ".Store.Price"),
            "currency": plain_int(store.get("Currency"), where + ".Store.Currency"),
        })
        for skin_index, skin in enumerate(store.get("Skins") or []):
            skin_where = f"{where}.Skins[{skin_index}]"
            temporary = skin.get("Temporary")
            temporary = temporary.strip() if isinstance(temporary, str) and temporary.strip() else None
            skin_id = crypto_int(skin.get("ID"), skin_where + ".ID")
            quality = plain_int(skin.get("Quality"), skin_where + ".Quality")
            skins.append({
                "weaponId": weapon_id, "skinId": skin_id, "quality": quality,
                "name": plain_text(skin.get("Name"), skin_where + ".Name"),
                "temporaryUntil": temporary,
            })
            skin_details.append({
                "weaponId": weapon_id, "skinId": skin_id, "quality": quality,
                "price": crypto_int(skin.get("Price"), skin_where + ".Price"),
                "temporary": temporary,
            })
    return weapons, skins, skin_details


def extract_player_skins(settings):
    result = []
    for key, part in (("PlayerStoreHead", 0), ("PlayerStoreBody", 1), ("PlayerStoreLegs", 2)):
        entries = settings.get(key)
        if not isinstance(entries, list):
            raise ExtractError(f"GameSettings: нет списка {key}")
        for index, entry in enumerate(entries):
            where = f"{key}[{index}]"
            result.append({
                "part": part,
                "skinId": crypto_int(entry.get("ID"), where + ".ID"),
                "price": crypto_int(entry.get("Price"), where + ".Price"),
                "currency": plain_int(entry.get("Currency"), where + ".Currency"),
            })
    return result


def extract_stickers(prefab):
    qualities_hex = prefab.get("arrayOfEnum016_1")
    ids_raw, names_raw = prefab.get("arrayOfCryptoInt1"), prefab.get("arrayOfText7")
    if not isinstance(qualities_hex, str) or not isinstance(ids_raw, list) or not isinstance(names_raw, list):
        raise ExtractError("StickersManager: нет arrayOfEnum016_1/arrayOfCryptoInt1/arrayOfText7")
    quality_bytes = bytes.fromhex(qualities_hex)
    if len(quality_bytes) % 4 != 0:
        raise ExtractError("StickersManager: arrayOfEnum016_1 не кратен 4 байтам")
    # Каждое качество — int32 little-endian (hex-строка из 4 байт на стикер).
    qualities = [int.from_bytes(quality_bytes[i:i + 4], "little") for i in range(0, len(quality_bytes), 4)]
    if not (len(qualities) == len(ids_raw) == len(names_raw)):
        raise ExtractError("StickersManager: длины массивов не совпадают "
                           f"({len(qualities)}/{len(ids_raw)}/{len(names_raw)})")
    return [{
        "stickerId": crypto_int(ids_raw[i], f"Stickers[{i}].ID"),
        "quality": qualities[i],
        "name": plain_text(names_raw[i], f"Stickers[{i}].Name"),
    } for i in range(len(qualities))]


def extract_cases(menu):
    result = []
    for kind, key in ((0, "arrayOfCase1"), (1, "arrayOfCase2")):
        entries = menu.get(key)
        if not isinstance(entries, list):
            raise ExtractError(f"Menu.unity: нет {key}")
        for index, entry in enumerate(entries, start=1):
            where = f"{key}[{index}]"
            price = crypto_int(entry.get("Price"), where + ".Price")
            money = crypto_bool(entry.get("Money"), where + ".Money")
            result.append({
                "kind": kind, "index": index,
                "name": plain_text(entry.get("Name"), where + ".Name"),
                "currency": plain_int(entry.get("Currency"), where + ".Currency"),
                "price": price,
                "weights": {
                    "normal": crypto_int(entry.get("Normal"), where + ".Normal"),
                    "base": crypto_int(entry.get("Base"), where + ".Base"),
                    "professional": crypto_int(entry.get("Professional"), where + ".Professional"),
                    "legendary": crypto_int(entry.get("Legendary"), where + ".Legendary"),
                },
                "fireStat": crypto_int(entry.get("FireStat"), where + ".FireStat"),
                "secretWeapon": crypto_int(entry.get("SecretWeapon"), where + ".SecretWeapon"),
                "moneyChance": MONEY_CHANCE_PERCENT if money else 0,
                "adOnly": kind == 0 and price == 0,
            })
    return result


def build_pools(weapons, skin_details, stickers):
    pools = []
    details_by_weapon = {}
    for skin in skin_details:
        details_by_weapon.setdefault(skin["weaponId"], []).append(skin)

    for quality in (1, 2, 3, 4):
        items = []
        for weapon in weapons:
            if weapon["lock"] or weapon["secret"]:
                continue
            for skin in details_by_weapon.get(weapon["id"], []):
                if skin["quality"] == quality and skin["price"] == 0 and skin["temporary"] is None:
                    items.append({"weaponId": weapon["id"], "skinId": skin["skinId"]})
        pools.append({"id": f"weapon:{quality}", "kind": 0, "quality": quality, "items": items})

    secret_items = []
    for weapon in weapons:
        if weapon["lock"] or not weapon["secret"]:
            continue
        for skin in details_by_weapon.get(weapon["id"], []):
            if skin["quality"] != 0 and skin["price"] == 0:
                secret_items.append({"weaponId": weapon["id"], "skinId": skin["skinId"]})
    pools.append({"id": "weapon:secret", "kind": 0, "quality": SECRET_POOL_QUALITY, "items": secret_items})

    for quality in (0, 1, 2):
        items = [{"stickerId": sticker["stickerId"]} for sticker in stickers if sticker["quality"] == quality]
        pools.append({"id": f"sticker:{quality}", "kind": 1, "quality": quality, "items": items})
    return pools


def build_catalog():
    settings = read_component(GAME_SETTINGS, "WeaponsStore:")
    prefab = read_component(STICKERS_PREFAB, "arrayOfEnum016_1:")
    menu = read_component(MENU_SCENE, "arrayOfCase1:")

    weapons, skins, skin_details = extract_weapons_and_skins(settings)
    player_skins = extract_player_skins(settings)
    stickers = extract_stickers(prefab)
    cases = extract_cases(menu)
    pools = build_pools(weapons, skin_details, stickers)

    def free_ids(items, take_id, is_free):
        return sorted(take_id(item) for item in items if is_free(item))

    catalog = {
        "weapons": weapons,
        "weaponSkins": skins,
        "playerSkins": player_skins,
        "stickers": stickers,
        "cases": cases,
        "starter": {
            "weapons": free_ids(weapons, lambda w: w["id"],
                                lambda w: not w["lock"] and not w["secret"] and w["price"] == 0),
            "head": free_ids(player_skins, lambda s: s["skinId"], lambda s: s["part"] == 0 and s["price"] == 0),
            "body": free_ids(player_skins, lambda s: s["skinId"], lambda s: s["part"] == 1 and s["price"] == 0),
            "legs": free_ids(player_skins, lambda s: s["skinId"], lambda s: s["part"] == 2 and s["price"] == 0),
            "money": STARTER_MONEY,
            "gold": STARTER_GOLD,
        },
        "rewards": {
            "nameChangePriceGold": NAME_CHANGE_PRICE_GOLD,
            "nameChangeCooldownSeconds": NAME_CHANGE_COOLDOWN_SECONDS,
            "adSilver": AD_SILVER,
            "adGold": AD_GOLD,
            "adCooldownSeconds": AD_COOLDOWN_SECONDS,
            "freeCaseGoldReward": FREE_CASE_GOLD_REWARD,
        },
        "pools": pools,
    }
    return catalog, len(settings["WeaponsStore"])


# --- самопроверка и вывод ---

FREE_CASE = {
    "kind": 0, "index": 1, "name": "Free", "currency": 0, "price": 0,
    "weights": {"normal": 30, "base": 15, "professional": 5, "legendary": 0},
    "fireStat": 0, "secretWeapon": 0, "moneyChance": 50, "adOnly": True,
}
REQUIRED_POOLS = ("weapon:1", "weapon:2", "weapon:3", "weapon:4",
                  "weapon:secret", "sticker:0", "sticker:1", "sticker:2")


def check_catalog(catalog, weapons_store_count, bad_word_count):
    weapons, skins = catalog["weapons"], catalog["weaponSkins"]
    stickers, cases, pools = catalog["stickers"], catalog["cases"], catalog["pools"]
    quality_counts = {}
    for skin in skins:
        quality_counts[skin["quality"]] = quality_counts.get(skin["quality"], 0) + 1
    by_weapon = {w["id"]: (w["price"], w["currency"]) for w in weapons}
    by_player_skin = {(p["part"], p["skinId"]): (p["price"], p["currency"]) for p in catalog["playerSkins"]}
    free_case = next((c for c in cases if c["kind"] == 0 and c["index"] == 1), None)
    base_case = next((c for c in cases if c["kind"] == 0 and c["index"] == 2), None)

    # Ожидания — из разведки A/C и ассетов; расхождение значит, что поменяли ассеты или парсер.
    checks = [
        ("weapons/weaponsStore 53/53", len(weapons) == 53 and weapons_store_count == 53),
        ("weaponSkins=769", len(skins) == 769),
        ("stickers=64", len(stickers) == 64),
        ("cases=8 (weapon 5, sticker 3)", len(cases) == 8
         and [sum(1 for c in cases if c["kind"] == k) for k in (0, 1)] == [5, 3]),
        ("weapon ids 1..53", sorted(w["id"] for w in weapons) == list(range(1, 54))),
        ("stickerSlots 0..16 и известные значения", all(0 <= w["stickerSlots"] <= 16 for w in weapons)
         and {wid: by_slots for wid, by_slots in ((w["id"], w["stickerSlots"]) for w in weapons) if wid in (1, 2, 31, 48)}
         == {1: 8, 2: 6, 31: 0, 48: 0}),
        ("уникальные (weaponId, skinId)", len({(s["weaponId"], s["skinId"]) for s in skins}) == len(skins)),
        ("sticker ids 0..63", sorted(s["stickerId"] for s in stickers) == list(range(64))),
        ("качество скинов 51/29/138/331/220", quality_counts == {0: 51, 1: 29, 2: 138, 3: 331, 4: 220}),
        ("все пулы непустые", all(pool["items"] for pool in pools)),
        ("пулы качеств на месте", {p["id"] for p in pools} >= set(REQUIRED_POOLS)),
        ("оружие 1/5/8/10/36: цены", by_weapon.get(1) == (4800, 0) and by_weapon.get(5) == (5200, 0)
         and by_weapon.get(8) == (8100, 0) and by_weapon.get(10) == (75, 1) and by_weapon.get(36) == (200, 1)),
        ("скины персонажа (0,1)/(1,5)/(2,1): цены", by_player_skin.get((0, 1)) == (6000, 0)
         and by_player_skin.get((1, 5)) == (80, 1) and by_player_skin.get((2, 1)) == (4000, 0)),
        ("Free-кейс", free_case == FREE_CASE),
        ("Base-кейс", base_case is not None and base_case["name"] == "Base"
         and base_case["price"] == 3000 and base_case["currency"] == 0 and base_case["moneyChance"] == 0
         and base_case["adOnly"] is False
         and base_case["weights"] == {"normal": 25, "base": 60, "professional": 10, "legendary": 5}),
        ("один adOnly-кейс", sum(1 for c in cases if c["adOnly"]) == 1),
        ("один кейс с moneyChance=50", sum(1 for c in cases if c["moneyChance"] == 50) == 1),
        ("starter", catalog["starter"] == {"weapons": [3, 4, 12], "head": [0, 8], "body": [0], "legs": [0],
                                           "money": 999999, "gold": 999999}),
        ("rewards", catalog["rewards"] == {"nameChangePriceGold": 0, "nameChangeCooldownSeconds": 3600,
                                           "adSilver": 50, "adGold": 1, "adCooldownSeconds": 10,
                                           "freeCaseGoldReward": 2}),
        ("словарь мата не пуст", bad_word_count > 0),
    ]
    errors = [f"{name}: не совпало" for name, ok in checks if not ok]
    if errors:
        raise ExtractError("Самопроверка не пройдена:\n  - " + "\n  - ".join(errors))


def load_bad_words():
    raw = BAD_WORDS.read_bytes()
    words = [line.strip() for line in raw.decode("utf-8").split("\n") if line.strip()]
    return raw, words, raw.count(b"\n")


def write_outputs(catalog, bad_words_raw):
    CATALOG_OUT.parent.mkdir(parents=True, exist_ok=True)
    CATALOG_OUT.write_text(json.dumps(catalog, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    BAD_WORDS_OUT.write_bytes(bad_words_raw)


def print_summary(catalog, weapons_store_count, bad_word_count, bad_word_newlines):
    skins, cases, rewards = catalog["weaponSkins"], catalog["cases"], catalog["rewards"]
    quality_counts = {q: sum(1 for s in skins if s["quality"] == q) for q in range(5)}
    parts = [sum(1 for s in catalog["playerSkins"] if s["part"] == p) for p in range(3)]
    pool_sizes = ", ".join(f"{p['id']}={len(p['items'])}" for p in catalog["pools"])
    print(f"weapons: {len(catalog['weapons'])}")
    print(f"weaponsStore: {weapons_store_count}")
    print(f"weaponSkins: {len(skins)} (quality {quality_counts})")
    print(f"playerSkins: {len(catalog['playerSkins'])} (head {parts[0]}, body {parts[1]}, legs {parts[2]})")
    print(f"stickers: {len(catalog['stickers'])}")
    print(f"cases: {len(cases)} (weapon {sum(1 for c in cases if c['kind'] == 0)}, "
          f"sticker {sum(1 for c in cases if c['kind'] == 1)})")
    print(f"badwords: {bad_word_count} (переводов строки: {bad_word_newlines})")
    print(f"pools: {len(catalog['pools'])} ({pool_sizes})")
    print(f"rewards: adSilver={rewards['adSilver']} adGold={rewards['adGold']} "
          f"adCooldownSeconds={rewards['adCooldownSeconds']} "
          f"nameChangePriceGold={rewards['nameChangePriceGold']} "
          f"nameChangeCooldownSeconds={rewards['nameChangeCooldownSeconds']} "
          f"freeCaseGoldReward={rewards['freeCaseGoldReward']}")


def main(argv):
    if [arg for arg in argv if arg != "--check"]:
        print("Использование: tools/extract_catalog.py [--check]", file=sys.stderr)
        return 2
    try:
        bad_words_raw, words, newlines = load_bad_words()
        catalog, weapons_store_count = build_catalog()
        if "--check" in argv:
            check_catalog(catalog, weapons_store_count, len(words))
        write_outputs(catalog, bad_words_raw)
        print_summary(catalog, weapons_store_count, len(words), newlines)
    except ExtractError as error:
        print("Ошибка: " + str(error), file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
