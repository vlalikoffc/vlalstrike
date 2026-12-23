#!/usr/bin/env python3
"""Чтение Unity-ассетов (мини-YAML) и декодирование Crypto*-полей клиента.

Используется tools/extract_catalog.py; ассеты только читаются, ничего не меняется.
"""

from pathlib import Path


class ExtractError(Exception):
    pass


# --- мини-парсер Unity YAML: только блочные mapping/sequence, скаляры строками ---

def split_key(text):
    if ": " in text:
        key, rest = text.split(": ", 1)
        return key.strip(), rest.strip()
    if text.endswith(":"):
        return text[:-1].strip(), ""
    raise ExtractError("Ожидалась строка 'ключ: значение', получено: " + text)


def parse_mapping(tokens, index, indent):
    result = {}
    while index < len(tokens):
        line_indent, text = tokens[index]
        if line_indent != indent or text.startswith("-"):
            break
        key, rest = split_key(text)
        index += 1
        if rest == "[]":
            result[key] = []
        elif rest == "{}":
            result[key] = {}
        elif rest != "":
            result[key] = rest
        elif index < len(tokens) and tokens[index][0] > indent:
            result[key], index = parse_block(tokens, index)
        elif index < len(tokens) and tokens[index][0] == indent and tokens[index][1].startswith("-"):
            result[key], index = parse_sequence(tokens, index, indent)
        else:
            result[key] = None
    return result, index


def parse_sequence(tokens, index, indent):
    items = []
    while index < len(tokens):
        line_indent, text = tokens[index]
        if line_indent != indent or not (text == "-" or text.startswith("- ")):
            break
        if text == "-":
            index += 1
            if index < len(tokens) and tokens[index][0] > indent:
                item, index = parse_block(tokens, index)
            else:
                item = None
        else:
            rest = text[2:].strip()
            if ": " not in rest and not rest.endswith(":"):
                # Скалярный элемент списка (например, имена стикеров).
                item = rest
                index += 1
            else:
                # Unity ставит продолжение элемента на 2 пробела правее дефиса.
                item_indent = indent + 2
                block = [(item_indent, rest)]
                index += 1
                while index < len(tokens) and tokens[index][0] >= item_indent:
                    block.append(tokens[index])
                    index += 1
                item, _ = parse_block(block, 0)
        items.append(item)
    return items, index


def parse_block(tokens, index):
    indent, text = tokens[index]
    if text == "-" or text.startswith("- "):
        return parse_sequence(tokens, index, indent)
    return parse_mapping(tokens, index, indent)


def read_component(path, marker):
    """Возвращает mapping компонента MonoBehaviour из документа ассета, где встречается marker."""
    documents, current = [], []
    for raw in Path(path).read_text(encoding="utf-8-sig").splitlines():
        if raw.startswith("--- "):
            if current:
                documents.append(current)
            current = []
        elif raw.strip() and not raw.startswith("%"):
            current.append(raw)
    if current:
        documents.append(current)

    for document in documents:
        if not any(marker in line for line in document):
            continue
        tokens = []
        for raw in document:
            stripped = raw.lstrip(" ")
            tokens.append((len(raw) - len(stripped), stripped.rstrip()))
        parsed, _ = parse_block(tokens, 0)
        if not isinstance(parsed, dict) or "MonoBehaviour" not in parsed:
            raise ExtractError(f"{Path(path).name}: документ с {marker} не является MonoBehaviour")
        return parsed["MonoBehaviour"]
    raise ExtractError(f"{Path(path).name}: не найден компонент с {marker}")


# --- декодирование Crypto* полей ---

def to_int32(value):
    value &= 0xFFFFFFFF
    return value - 0x100000000 if value >= 0x80000000 else value


def crypto_int(node, where):
    if not isinstance(node, dict) or not isinstance(node.get("hiddenValue"), str):
        raise ExtractError(f"{where}: ожидался CryptoInt")
    return to_int32(int(node["hiddenValue"]) ^ int(node["cryptoKey"]))


def crypto_bool(node, where):
    if not isinstance(node, dict):
        raise ExtractError(f"{where}: ожидался CryptoBool")
    return ((int(node["hiddenValue"]) ^ int(node["cryptoKey"])) & 0xFF) != 0x20


def plain_int(value, where):
    try:
        return int(value)
    except (TypeError, ValueError) as error:
        raise ExtractError(f"{where}: ожидалось целое, получено {value!r}") from error


def plain_text(value, where):
    if not isinstance(value, str):
        raise ExtractError(f"{where}: ожидалась строка, получено {value!r}")
    return value
