# BSMAP001 — формат выгрузки карт Block Strike 6.1.4

Источник: 70 сцен `client/Assets/Levels/Maps/**/*.unity`, сгенерировано `tools/unity-map-exporter`.
Файлы данных: `server/maps/<id>.bsmap`, `server/maps/manifest.json`, `server/maps/map-variants.json`.
Все числа — little-endian. Строки — UTF-8, в бинарнике только индексы пула строк.
Секреты/абсолютные пути/время генерации в файлы не попадают; экспорт детерминирован.

## 1. Заголовок файла (128 байт)

| Смещение | Размер | Поле |
|---:|---:|---|
| 0 | 8 | magic `BSMAP001` (ASCII) |
| 8 | 4 | u32 `formatVersion` = 1 |
| 12 | 8 | `gameVersion` = `"6.1.4\0\0\0"` |
| 20 | 4 | u32 `flags`: bit0 = 1 (payload сжат raw DEFLATE, RFC 1951, без zlib/gzip-заголовка); остальные биты 0 |
| 24 | 4 | u32 `payloadUncompressedSize` |
| 28 | 4 | u32 `payloadCompressedSize` |
| 32 | 8 | u64 `fileSize` = 128 + payloadCompressedSize |
| 40 | 32 | `sceneSha256` — SHA-256 сырых байт исходного `.unity` |
| 72 | 32 | `payloadSha256` — SHA-256 несжатого payload (все байты после заголовка до сжатия) |
| 104 | 24 | нули (reserved) |

Далее 128..fileSize — payload (raw DEFLATE). Декодированный payload начинается с таблицы секций.

## 2. Таблица секций payload

```
u32 sectionCount (=11)
sectionCount * 24 bytes:
  char[4] tag
  u32     version = 1
  u64     offset  (от начала payload, выровнен на 8)
  u64     length
padding до 8 байт
```
Порядок секций фиксирован:
`STR `, `HIER`, `BOX `, `MESH`, `MPOO`, `RB  `, `SCRP`, `MODE`, `SPWN`, `EVNT`, `META`.
Каждая секция начинается с offset, кратного 8. Неизвестные tag'и загрузчик пропускает, но перечисленные обязательны.

Примитивы ниже: `u8/u16/u32/u64`, `i32/i64`, `f32` (IEEE-754), `bool` = u8 0/1, `str` = u32 индекс в пуле строк.

## 3. Строки `STR `

```
u32 count
repeat count: u32 byteLen; byte[byteLen] utf8   # без NUL
```
Индекс 0 = пустая строка `""` (в пуле не хранится); индексы 1..count = записи по порядку.

## 4. Иерархия `HIER`

Включены все GameObject с `layer != 21` (UI-слой 21 исключён по слою, не по имени). ID 1..count — DFS-порядок
корней сцены и детей Transform. Если родитель исключён (слой 21), `parentId=0`, путь всё равно полный.

```
u32 count
repeat:
  u32 id; u32 parentId; u32 fileId; u32 layer
  str name; str path; str tag
  u32 flags   # bit0 activeSelf, bit1 activeInHierarchy, bit2 isStatic
  f32 localPos[3]; f32 localRot[4] (x,y,z,w); f32 localScale[3]
  f32 worldPos[3]; f32 worldRot[4] (x,y,z,w); f32 worldScale[3] (= lossyScale)
```

## 5. BoxCollider `BOX `

Все BoxCollider на включённых GameObject.

```
u32 count
repeat:
  u32 id; u32 gameObjectId; u32 layer; str tag
  u32 flags   # bit0 isTrigger, bit1 enabled, bit2 activeInHierarchy, bit3 hasAttachedRigidbody,
              # bit4 worldHasShear (мировые оси не ортогональны из-за вложенного масштаба/поворота — брать worldMatrix)
  u32 rigidbodyId      # 0 или id в RB (Collider.attachedRigidbody, включая родительский RB)
  str physicMaterial   # guid ассета PhysicMaterial или "" (0)
  u32 fileId
  f32 centerLocal[3]; f32 sizeLocal[3]
  f32 worldMatrix[16]  # Unity Matrix4x4 m00..m33 row-major; перевод в мир: p_world = M * p_local (m03,m13,m23)
  f32 worldCenter[3]
  f32 worldHalfExtents[3]  # 0.5 * worldSize (по мировым осям поворота), неотрицательный
  f32 worldRotation[4] (x,y,z,w)
  f32 worldSize[3]         # |size| * |lossyScale| покомпонентно (неотрицательный)
```

## 6. Пул мешей `MPOO`

Уникальные Mesh из MeshCollider.sharedMesh, отсортированы по ключу (asset guid, иначе `inline:<name>`).
Вершины/индексы — в локальных координатах меша (как в `Mesh.vertices`/`Mesh.triangles`).

```
u32 count
repeat:
  u32 meshIndex (1..count)
  str guid      # guid ассета или ""
  str name      # Mesh.name
  u32 flags     # зарезервировано, 0
  u32 vertexCount; u32 indexCount; u32 subMeshCount
  f32 boundsMin[3]; f32 boundsMax[3]
  f32 vertices[vertexCount * 3]
  i32 indices[indexCount]    # 3 индекса на треугольник
```

## 7. MeshCollider `MESH`

```
u32 count
repeat:
  u32 id; u32 gameObjectId; u32 meshIndex   # 0 = нет меша (missingMesh)
  u32 layer; str tag
  u32 flags   # bit0 convex, bit1 isTrigger, bit2 enabled, bit3 activeInHierarchy,
              # bit4 hasAttachedRigidbody, bit5 missingMesh (meshIndex == 0)
  u32 rigidbodyId; str physicMaterial; u32 fileId
  f32 worldMatrix[16]   # Transform.localToWorldMatrix; мир = M * вершина
```
Коллайдеры с `meshIndex=0` сохраняются в секции (счётчики совпадают с эталоном), геометрию не дают;
загрузчик обязан пропускать их с флагом, а не падать.

## 8. Rigidbody `RB  `

Включены Rigidbody с GameObject не слоя 21, кроме объектов с компонентом `Camera` (у служебной камеры
сцены есть kinematic Rigidbody; без её исключения сумма 166 вместо эталонных 96).

```
u32 count
repeat:
  u32 id; u32 gameObjectId; u32 layer
  u32 flags   # bit0 enabled, bit1 activeInHierarchy
  u32 fileId
  f32 mass; f32 drag; f32 angularDrag
  u8 useGravity; u8 isKinematic; u8 pad[2] = 0
  u32 constraints; u32 interpolation; u32 collisionDetection
```

## 9. MonoBehaviour `SCRP`

Включены все MonoBehaviour на включённых GameObject, кроме ProBuilder (script guid `0a6658bbeae4e9f8c59fa164f42fbe47`).
Порядок записей: gameObjectId asc, class asc (ordinal), fileId asc; id 1..count.

```
u32 count
repeat:
  u32 id; u32 gameObjectId
  str class        # имя класса, например "MonoBehaviour006"
  str scriptGuid   # guid .cs.meta
  u32 fileId
  u32 flags        # bit0 enabled, bit1 activeInHierarchy
  u32 fieldBlobLen; byte[fieldBlobLen] fieldBlob
```

`fieldBlob` — все сериализованные поля компонента (порядок Unity), кроме служебных:
`m_ObjectHideFlags, m_CorrespondingSourceObject, m_PrefabInstance, m_PrefabAsset, m_GameObject, m_Enabled, m_EditorHideFlags, m_Script, m_Name, m_EditorClassIdentifier`.

```
u32 fieldCount
repeat: str fieldName; Value
```

### Value (TLV)
| type | значение | payload |
|---:|---|---|
| 0 | NULL | — |
| 1 | I64 | i64 |
| 2 | F32 | f32 |
| 3 | F64 | f64 |
| 4 | BOOL | u8 |
| 5 | STRING | str |
| 6 | REF | Ref (21 байт) |
| 7 | ARRAY | u32 count; count * Value |
| 8 | STRUCT | u32 fieldCount; repeat { str name; Value } (Vector/Quaternion/Color/Rect/Bounds/вложенные struct) |
| 9 | UNITYEVENT | u32 callCount; call[callCount] |

### Ref (21 байт)
```
u8  kind: 0=null, 1=включённый GameObject (id=HIER id),
          2=включённый компонент сцены (typeStr; id: Transform→gameObjectId, BoxCollider→BOX id,
            MeshCollider→MESH id, Rigidbody→RB id, MonoBehaviour→SCRP id, прочий→0),
          3=внешний ассет (guidStr, typeStr, fileId=localFileId),
          4=исключённый компонент/GO (слой 21 или ProBuilder; typeStr, fileId если известен),
          5=прочее/неразрешённое (typeStr)
u32 id
u64 fileId
str typeStr    # "GameObject", "Transform", "BoxCollider", "MonoBehaviour023", имя типа ассета
str guidStr    # guid ассета для kind=3, иначе 0
```

### UnityEvent Call
```
Ref target
str targetAssemblyTypeName
str methodName
u32 mode
Ref objectArgument
str objectArgumentAssemblyTypeName
i32 intArgument
f32 floatArgument
str stringArgument
u8  boolArgument
u32 callState
```

## 10. Mode Object `MODE`

Обёртки `MonoBehaviour177/233/056/355` (подробные поля — в `SCRP[scriptId]`).

```
u32 count
repeat:
  u32 id; u32 scriptId; u32 gameObjectId
  u32 kind                 # 177/233/056/355
  u32 requiredModeMask     # бит N = GameMode N: 177→1<<gameMode3 (7 Zombie / 12 Only),
                           # 233→(1<<16)|(1<<19) (Bomb/Bomb2), 056→1<<22 (Escort), 355→1<<21 (Murder)
  u32 flags                # bit0 enabled, bit1 activeInHierarchy
  u32 childGoCount; u32 childGoIds[childGoCount]   # из arrayOfGameObject2 и др. массивов GO-ссылок
  u32 refCount; repeat { str fieldName; Ref ref }  # прямые ссылки полей обёртки
```

## 11. Спавны `SPWN`

```
u32 managerCount     # должно быть 1 (RoundManager/SpawnManager, MonoBehaviour044)
repeat manager:
  u32 scriptId; u32 gameObjectId
  u32 bluePointId; u32 redPointId; u32 staticPointId   # 0 = ссылка отсутствует
  u32 randomCount; u32 randomPointIds[randomCount]
u32 pointCount       # все MonoBehaviour251 сцены (Blue/Red/Static/Random + дополнительные)
repeat point:
  u32 id; u32 scriptId; u32 gameObjectId
  u32 role           # 0=не используется менеджером, 1=Blue, 2=Red, 3=StaticPoint, 4=Random
  u32 randomIndex    # 1..N для role=4, иначе 0
  u32 flags          # bit0 positionZero (worldPos == 0,0,0), bit1 activeInHierarchy, bit2 positionFinite
  f32 worldPos[3]; f32 worldRot[4] (x,y,z,w); f32 eulerAngles[3]; f32 localScale[3]  # Scale = радиус разброса Random
```

## 12. Плоский список UnityEvent-вызовов `EVNT`

```
u32 count
repeat:
  u32 ownerScriptId; str fieldName; u32 eventArrayIndex; u32 callIndex
  Call (как в п.9)
```
Дублирует persistent calls из `SCRP` для удобства серверной таблицы триггеров.

## 13. Метаданные `META`

UTF-8 JSON без BOM (длина = длина секции). Справочно/для сверки: `sceneName`, `scenePath`
(относительно `client/`), `modes` (из расшифрованного SceneManager), `buildSettingsEnabled`,
`counts`, `modeControllers`, `warnings`, `missingRefs`. Авторитетные данные — бинарные секции.

## 14. `manifest.json` и `map-variants.json`

`manifest.json`:
```
{ "formatVersion":1, "gameVersion":"6.1.4", "bsmapMagic":"BSMAP001",
  "mapCount":70,
  "totals":{ "gameObjects":int, "boxColliders":int, "boxSolid":int, "boxTrigger":int,
             "meshColliders":int, "meshSolid":int, "meshTrigger":int, "meshConvex":int,
             "meshMissing":int, "triangles":int, "vertices":int, "uniqueMeshes":int,
             "rigidbodies":int, "spawnManagers":int, "spawnPoints":int,
             "modeObjects":int, "modeObjectsByKind":{"177":n,"233":n,"056":n,"355":n},
             "monoBehaviours":int, "unityEventCalls":int },
  "maps":[ { "id":"dust", "name":"Dust",
             "scene":"Assets/Levels/Maps/Others/Dust/Dust.unity",
             "file":"dust.bsmap", "sizeBytes":int, "fileSha256":"hex",
             "sceneSha256":"hex", "payloadSha256":"hex",
             "modes":[int], "counts":{те же ключи, что totals, без modeObjectsByKind? с ним},
             "modeControllers":["MonoBehaviour004",...], "modeObjects":[{...}],
             "flags":[...], "warnings":[...] } ] }
```
`triangles`/`vertices` считаются по использованиям коллайдеров (сумма по 1 426 MeshCollider), как в эталоне;
пул `MPOO` при этом содержит 1 424 уникальных меша.

`map-variants.json`:
```
{ "formatVersion":1, "gameVersion":"6.1.4",
  "modeSource":"decoded Assets/Resources/others/SceneManager.txt (key not stored)",
  "modes":[ { "gameMode":int, "name":str, "maps":[id], "scenes":[name],
              "missingScenes":[name], "unused":bool, "reason":str|null,
              "requiredModeObjects":[str], "audit":{...} } ],
  "unusedModes":[{ "gameMode":17, "name":"BuildBattle", "reason":"..." }],
  "missingScenes":[{ "scene":"Build Battle", "modes":[17], "unused":true }],
  "mapVariants":[ { "id", "name", "scene", "modes", "modeControllers", "modeObjects",
                    "hasSpawns", "spawns":{...}, "missingRefs":[], "warnings":[], "flags":[] } ],
  "anomalies":[ { "map":id, "code":str, "detail":str } ] }
```
Режимы 17 (Build Battle), отсутствующие сцены `Build Battle`/`Creative`/`Dropper` помечаются `unused:true`
и не считаются потерянными. Аномалии (`Factory`/`Dust 2x2` Bomb-обёртка, `Office` без Murder-обёртки,
`3000` с `gameMode3=12`, `50Traps` `m_Mesh=0`, нулевые/совпадающие спавны) сохраняются как есть с флагами/предупреждениями.
