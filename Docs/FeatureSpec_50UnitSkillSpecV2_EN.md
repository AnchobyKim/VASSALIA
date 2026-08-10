# Feature Spec: 50-Unit Stat and Skill Specification v2

## Document Control

- Feature: `FEAT-UNIT-SKILL-V2-001`
- Status: Bespoke runtime branches implemented; compile verification complete, Play Mode evidence pending
- Confirmed authority: `C:\Users\wiseongjun\Downloads\GashaGame_50Units_Complete_SkillSpec_v2.xlsx`
- Authoritative ranges: `기물목록_완성!A1:W51`, `Skill_Impl!A1:R51`, and `Codex_Rules!A1:B28`
- Reused requirements: `REQ-DEMO-034` (combat target facing) and `REQ-DEMO-028` (Unity-primitive combat presentation)
- Supersession: the workbook v2 values supersede conflicting unit stats, starting/maximum Mana, skill names, skill formulas, targeting, timing, ranges, movement, control, duration, and special rules in earlier baselines or implementation-status documents. Stable unit IDs `char_001` through `char_050` remain unchanged.

## Confirmed Intent

All 50 units use the exact authored data from the workbook. Runtime and presentation code must not reinterpret prose into approximate coefficients or preserve obsolete prototype skill behavior. The game must visibly communicate attacks, skill delivery, and persistent statuses using only Unity built-in primitives, built-in particle-system shapes, generated/basic materials, and existing project fonts; no external model, texture, or VFX package is required.

The two workbook unit sheets agree on all 50 IDs, names, skill names, starting Mana, and maximum Mana. Cost distribution remains 11/10/11/11/7 for costs 1/2/3/4/5. `Codex_Rules` is authoritative for shared edge cases and deterministic resolution.

## Requirements

| Requirement | Rule | Status |
| --- | --- | --- |
| `REQ-DEMO-034` | Preserve living-unit yaw facing toward the current target, with emitted attack/skill target priority and safe handling of dead or inactive targets. | Reused; implemented |
| `REQ-DEMO-028` | Present melee, projectile, direct, line, cone, area, charge, teleport, delayed, channel, and persistent effects with Unity primitives without mutating simulation state. | Reused and expanded; implemented |
| `REQ-UNITV2-001` | Import exactly 50 stable records (`char_001`-`char_050`) and map every authored cost, lineage/job, range profile, role, start/max Mana, HP, Physical Attack, Magic Attack, Attack Speed, Physical Defense, Magic Defense, and basic-attack range field. | Implemented; exact-data verification pending |
| `REQ-UNITV2-002` | Map each `Skill_Impl` row by stable ID, retaining the exact skill name, damage type, target selector, area, cast/tick timing, three star-level values, coefficients, healing, shield, duration, control, movement, and bespoke rule. | Implemented with explicit per-unit dispatch; Play Mode matrix pending |
| `REQ-UNITV2-003` | Apply the workbook formula exactly: `starBaseDamage[clamp(star-1,0,2)] + currentPhysicalAttack * physicalCoefficient + currentMagicAttack * magicCoefficient`, followed by the existing Physical/Magic defense mitigation selected by damage type. Percent values such as `120%` map to runtime `1.20`; `-` means zero/not used. | Implemented; deterministic verification pending |
| `REQ-UNITV2-004` | Initialize combat Mana from authored start Mana, spend authored maximum Mana when casting begins, and preserve the existing shared Mana-gain rules. Skill range is independent from basic-attack range. | Implemented; runtime verification pending |
| `REQ-UNITV2-005` | Preserve `Codex_Rules`: Chebyshev range, deterministic grid lines/cones/ties/density, healing cap, refresh/replace shield and same-source status semantics, non-critical DoT by default, stun/taunt rules, blocked displacement fallback, deterministic movement fallback, seeded RNG only, and no recursive damage transfer. | Bespoke branches compile verified; `char_004` persists on the run-owned instance |
| `REQ-UNITV2-006` | Persistent status VFX must visibly distinguish at least Burn, Poison, Bleed, Mark, Curse/DoT, Shield, Heal, Buff, Defense Down, Stun, Taunt, stealth/untargetable, and persistent ground zones. | Implemented prototype; visual validation pending |
| `REQ-UNITV2-007` | VFX are presentation-only, follow the affected combatant or authored ground cell for the authoritative lifetime, refresh without duplicate residue when gameplay refreshes, and disappear on expiry, cleanse, death, combat reset, or object teardown. | Implemented prototype; lifecycle validation pending |

## Data and Formula Mapping

- Star-indexed arrays use workbook order 1/2/3-star and clamp invalid runtime star values to indices 0/1/2.
- Damage uses the current runtime attack stats at resolution time. Defense mitigation remains owned by the existing combat domain.
- Healing is capped at maximum HP and applies existing healing modifiers immediately before the final heal.
- Shields are timed instances. Reapplication by the same caster/skill replaces with the greater value and refreshes duration unless the workbook explicitly defines one-cast accumulation by targets hit.
- Same-caster/same-skill buffs, debuffs, and DoTs refresh rather than stack unless a row explicitly says otherwise. DoT does not critically strike unless another confirmed rule enables skill criticals.
- Ties resolve by current attack target and then lowest board index. No new unseeded random target selection is permitted.
- Authored run-persistent growth (including `char_004`) must live outside temporary combat state and reset only at run end/new run. `char_046` damage transfer uses the protected ally's final incoming damage, forbids recursion, and then applies the guardian's own reduction. `char_048` skill growth stacks independently from Demon Lord lineage behavior.

## Unity-Primitive Visual Language

| Gameplay state/delivery | Built-in presentation contract |
| --- | --- |
| Burn | Orange/red rising spheres or particle billboards with a warm emissive/basic material |
| Poison | Green/purple rising bubbles using small spheres/particles; visually distinct from healing |
| Bleed | Dark-red droplets/pulses below the torso |
| Mark / command mark | Thin cylinder halo and vertical indicator above the target; team/hostility color identifies ownership |
| Curse / generic DoT | Purple orbiting spheres or ring pulse |
| Shield | Cyan/blue transparent sphere or cylinder shell around the protected unit |
| Heal | Green upward motes and a short expanding ring |
| Buff / defense down | Upward gold/blue motes for buffs; downward red/purple pulse for reductions |
| Stun / taunt | Yellow orbiting cubes for stun; orange/red ground ring for taunt |
| Stealth / untargetable | Reduced-opacity cool-gray shell with a short dissolve-like particle fade; gameplay targetability remains authoritative |
| Projectile / line / cone / area | Sphere/capsule projectile, stretched cube/capsule line, primitive cone-sector approximation, and cylinder/quad area telegraph respectively |
| Charge / teleport / pull / knockback | Directional trail and destination ring; presentation follows the authoritative committed movement result |
| Persistent ground zone | Transparent cylinder/quad footprint plus low-rate particles, bound to the authoritative duration and cell set |

Materials may be generated from the active built-in/URP-compatible shader and cached by semantic color. Effects should be pooled where practical and must never calculate damage, targeting, status duration, or movement.

## Implementation Tasks

| Task | Requirements | Implemented files | Definition of Done |
| --- | --- | --- | --- |
| `TASK-DEMO-034-IMPL` | `REQ-DEMO-034`, `REQ-UNITV2-001`-`005` | `DemoContentSeeds.cs`, `CombatSkillCatalog.cs`, `CombatSimulation.cs`, `AutoCombatController.cs`, `UnitView.cs` | All workbook records/formulas are mapped by stable ID; combat remains deterministic; facing follows authoritative targets; project compiles. |
| `TASK-DEMO-028-STATUSVFX` | `REQ-DEMO-028`, `REQ-UNITV2-006`, `REQ-UNITV2-007` | `CombatSkillCatalog.cs`, `CombatSimulation.cs`, `AutoCombatController.cs`, `CombatPrimitiveVfx.cs`, `UnitView.cs` | Delivery and persistent status events produce distinct Unity-primitive feedback, refresh/expire cleanly, and do not mutate combat results. |

The six implementation files in scope are `DemoContentSeeds.cs`, `CombatSkillCatalog.cs`, `CombatSimulation.cs`, `AutoCombatController.cs`, `CombatPrimitiveVfx.cs`, and `UnitView.cs`.

## BDD Acceptance Criteria

| Acceptance | Related requirement | Given | When | Then | Status |
| --- | --- | --- | --- | --- | --- |
| `AC-UNITV2-001-CATALOG` | `REQ-UNITV2-001` | The workbook and runtime catalog are loaded. | Stable IDs are compared. | Exactly 50 unique records exist, `char_001`-`char_050`, and every authored name, cost, stat, range, start Mana, and maximum Mana matches the workbook exactly. | Static/runtime comparison pending |
| `AC-UNITV2-002-SKILLS` | `REQ-UNITV2-002` | All 50 `Skill_Impl` rows are available. | Runtime skill data are compared by stable ID and star level. | Every name, damage type, target, range, timing, base value, coefficient, heal, shield, duration, control, movement, and special rule matches exactly. | Full matrix pending |
| `AC-UNITV2-003-FORMULA` | `REQ-UNITV2-003`, `REQ-UNITV2-004` | Deterministic 1/2/3-star casters have known current stats and Mana. | Each skill resolves. | Pre-mitigation values equal the exact authored base-plus-PA-plus-MA formula, correct mitigation is applied, start/max Mana are exact, and casting spends maximum Mana once at cast start. | Deterministic test pending |
| `AC-UNITV2-004-RULES` | `REQ-UNITV2-005` | Ties, occupied cells, board edges, dead targets, refreshes, cleanses, and repeated casts are prepared. | Targeting, movement, control, DoT, shield, transfer, or persistent growth resolves. | Results follow `Codex_Rules`, remain deterministic under the same seed, and produce no invalid state or console error. | Bespoke edge matrix pending |
| `AC-UNITV2-005-STATUSVFX` | `REQ-DEMO-028`, `REQ-UNITV2-006`-`007` | Burn, Poison, Bleed, Mark, Curse, Shield, Heal, Buff/Debuff, Stun, Taunt, stealth/untargetable, and a ground zone are applied. | Combat presentation updates through apply, refresh, cleanse/expiry, death, and combat teardown. | Each state is visually distinguishable using Unity primitives/basic materials, follows its owner/cell, refreshes without orphan duplicates, and is removed at the authoritative lifecycle boundary. | Play Mode visual validation pending |
| `AC-UNITV2-006-DELIVERY` | `REQ-DEMO-028`, `REQ-DEMO-034` | Representative melee, projectile, line, cone, area, delayed, channel, charge, teleport, pull, and knockback skills cast. | Their combat events resolve. | Delivery-appropriate primitive feedback appears, the source faces the event target when valid, and visuals do not alter deterministic combat outcomes. | Play Mode matrix pending |
| `AC-UNITV2-007-COMPILE-RUNTIME` | all | The implementation is present in the Unity project. | Runtime and Editor assemblies compile and the 50-skill deterministic/Play Mode suite runs. | Compilation has zero errors; all 50 skills execute without unhandled exceptions; no VFX object survives combat teardown; failures identify the exact unit ID and rule branch. | Evidence pending |

## Bespoke Status and Handoff

`CombatSimulation.BespokeSkills.cs` and `CombatSimulation.BespokeSkills21To50.cs` now provide explicit deterministic branches for escalating/refreshable DoT (`char_008`, `char_019`, `char_020`, `char_029`), defense-resolved excess-damage chaining (`char_009`), delayed/death-triggered explosions, repeated retargeted shots, board-edge Bresenham lines, cleanses, refreshable enter/exit zones, dynamic non-recursive damage transfer (`char_046`), multi-target displacement, blocked-cell fallbacks, and combat-long self-scaling (`char_048`). Confirmed casts share one post-cast equipment/talisman hook after generic or bespoke dispatch, and target-cell snapshot skills continue when the selected unit dies. `DemoValidationRunner` guards the three implementation groups, corrected catalog constants, and the full 50-skill cast path. `char_004` stores its capped +30 Attack growth on the authoritative run-lived `OwnedUnit`; recent damage contribution awards the stack, enemy copies gain combat-only stacks, and only player-owned copies write back to run state. New run instances naturally start at zero. Synthesis preserves the highest participating instance bonus without summing consumed copies, matching the existing single-survivor instance flow while preventing merge multiplication. No long-term save format was introduced.

Remaining validation gap: the deterministic Editor suite and compilation pass, but the exhaustive Play Mode edge matrix (especially simultaneous zone boundary movement, multiple protectors, and every VFX cleanup boundary) still requires Input Agent evidence before those acceptance rows can be marked Play Mode Verified.

Validation level for this document: Compile Verified plus deterministic Editor validation. Confidence: Medium; Play Mode behavior/visual evidence remains outstanding.
