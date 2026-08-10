# FEAT-ENCOUNTER-001 — Data-Driven Normal, Elite, and Boss Encounters

Status: Implemented; Play Mode Verified  
Authority: confirmed user intent dated 2026-08-09

## Production Behavior

Normal, Elite, and Boss nodes use designer-authored `EnemyEncounterSO` assets as the complete enemy-composition source of truth. Normal/Elite lookup uses `Chapter + Encounter Kind + Stage`; Boss lookup uses `Chapter + Boss` because the Boss is Node 16 outside Stage1..Stage5. Runtime preserves every authored Unit, Star, Equipment, and A1-D8 coordinate and applies no automatic difficulty upgrade.

## Requirements and Tasks

| Requirement | Rule | Task | Unity target | Status |
| --- | --- | --- | --- | --- |
| `REQ-ENCOUNTER-001` | One Encounter asset owns the complete enemy formation. | `TASK-ENCOUNTER-001` | `EnemyEncounterSO`, `EnemySpawnData` | Implemented |
| `REQ-ENCOUNTER-002` | A1-D8 map to enemy rows 0-3/columns 0-7; duplicates are invalid. | `TASK-ENCOUNTER-002` | coordinate utility, validation, Inspector | Implemented |
| `REQ-ENCOUNTER-003` | Normal/Elite use Chapter + Kind + Stage; Boss uses Chapter + Boss with Stage ignored. | `TASK-ENCOUNTER-003` | stage utility, Pool SO, selector | Implemented |
| `REQ-ENCOUNTER-004` | Every combat kind uses the same selected authored Encounter for preview and combat. | `TASK-ENCOUNTER-004` | controller, board, combat | Implemented |
| `REQ-ENCOUNTER-005` | Designers edit formations through a clickable 4x8 Inspector with catalog-backed selectors. | `TASK-ENCOUNTER-005` | custom Inspectors | Implemented |
| `REQ-ENCOUNTER-006` | Invalid content/duplicate pools are surfaced and Duplicate assets remain independent. | `TASK-ENCOUNTER-006` | validators and validation runner | Implemented |

## Acceptance Criteria

| Acceptance | Given / When / Then | Evidence |
| --- | --- | --- |
| `AC-ENCOUNTER-001-STAGE` | Given Node 1..15, when Stage is calculated, then each consecutive three-node range maps to Stage1..Stage5. | Automated regression passed. |
| `AC-ENCOUNTER-002-COORD` | Given A1..D8, when preview/combat resolves it, then A-D map to rows 0-3 and 1-8 to columns 0-7. | Automated + Play Mode passed. |
| `AC-ENCOUNTER-003-POOL` | Given Chapter/Node, when selection runs, then exactly one Pool is required and one registered Encounter is selected. | Chapter 1/2 x Node 1-15 matrix passed. |
| `AC-ENCOUNTER-004-SPAWN` | Given authored Unit/Star/Equipment/Coordinate, when combat starts, then every value is preserved. | `ENCOUNTER_RUNTIME_OK`, Play Mode. |
| `AC-ENCOUNTER-005-EDITOR` | Given an Encounter Inspector, when cell/data changes, then preview synchronizes and invalid data is warned. | Compile/Unity Inspection; exhaustive click replay pending. |
| `AC-ENCOUNTER-006-DUPLICATE` | Given a Chapter 1 Encounter, when duplicated and edited, then source data remains unchanged. | Source 1-star/0 equipment; copy 2-star/1 equipment. |
| `AC-ENCOUNTER-007-ELITE-BOSS` | Given Elite Node 1..15 or Boss Node 16, when combat content resolves, then the matching Elite Stage Pool or Chapter Boss Pool supplies the exact formation. | `ELITE_RUNTIME_OK` and `BOSS_RUNTIME_OK`, Play Mode. |

## Data Ownership and Validation

- Authored: Encounter and Pool assets under `Resources/Encounter`, organized by Chapter and Stage; Pool assets may live in any subfolder under that root.
- Runtime: one cached selection and resolved `EnemyCombatantSeed` list for the active Normal, Elite, or Boss node.
- Existing content: hidden stable keys selected only through catalog-backed dropdowns resolve to runtime `UnitDefinition` and `DemoRelicCatalog.EquipmentRelics` entries.
- Save: selection is not currently persisted across process restarts.
- Validation: Play Mode Verified and Windows Player Build Verified. Confidence: High for selection/spawn, Medium for editor UX. Remaining gaps: exhaustive Inspector click/Undo replay and production balance review. The development build succeeded with package/shader warnings unrelated to Encounter code.
