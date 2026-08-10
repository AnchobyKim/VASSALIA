# Component Contract — Data-Driven Enemy Encounter

Feature `FEAT-ENCOUNTER-001`; Requirements `REQ-ENCOUNTER-001..006`; Tasks `TASK-ENCOUNTER-001..006`.

| Type | Responsibility | Non-responsibility |
| --- | --- | --- |
| `EnemyEncounterSO` | Own complete formation; validate/resolve existing Unit and Equipment content. | Does not choose Chapter/Stage or scale difficulty. |
| `EnemyEncounterPoolSO` | Associate Chapter + Kind + Stage, or Chapter + Boss, with reusable Encounters. | Does not own composition. |
| `EncounterSelector` | Enforce unique Pool lookup and random Encounter selection. | Does not mutate authored data. |
| `DemoGameController` | Cache one Normal/Elite/Boss selection per Chapter/Node/Kind for preview and combat. | Does not auto-upgrade enemies. |
| `CombatSimulation` | Construct exact Star, Equipment, Row, and Column values. | Does not reroll authored values. |

## Serialized Contract

| Owner | Field | Type | Validation |
| --- | --- | --- | --- |
| Encounter | `encounterId` | string | non-empty |
| Encounter | `contentCatalog` | `GameContentCatalog` | required for catalog selection |
| Encounter | `enemies` | `List<EnemySpawnData>` | non-empty; unique valid coordinates |
| Spawn | `coordinate` | `EnemyBoardCoordinate` | A1-D8 |
| Spawn | `unitId` | hidden stable key | catalog dropdown; runtime Unit resolution |
| Spawn | `star` | int | 1..3 |
| Spawn | `equipmentIds` | hidden stable keys | 0..3 existing Equipment entries |
| Pool | `chapter`, `encounterKind`, `stage` | int, enum, enum | Chapter >= 1; Stage applies to Normal/Elite and is ignored for Boss |
| Pool | `encounters` | list | non-empty; no null entries |

Missing, empty, or duplicate Pools block Normal, Elite, and Boss combat and log an error. Invalid Encounter content is warned in the Inspector and rejected at runtime. Combat never silently falls back to random enemies. Editor code is isolated under `Scripts/Editor`.
