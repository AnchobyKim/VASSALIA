using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;
using UnityEngine;

namespace Vassalia.Combat
{
    // REQ-DEMO-034 / TASK-DEMO-034-IMPL: deterministic v2 workbook skill behaviors.
    public sealed partial class CombatSimulation
    {
        private static readonly HashSet<string> BespokeSkillIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "char_002", "char_003", "char_004", "char_005", "char_006", "char_007", "char_008", "char_009", "char_011", "char_012", "char_013", "char_014", "char_015",
            "char_016", "char_017", "char_018", "char_019", "char_020", "char_021", "char_022", "char_023",
            "char_024", "char_025", "char_026", "char_027", "char_028", "char_029", "char_030", "char_031",
            "char_032", "char_033", "char_034", "char_035", "char_036", "char_037", "char_038", "char_039",
            "char_040", "char_041", "char_042", "char_043", "char_044", "char_045", "char_046", "char_047",
            "char_048", "char_049", "char_050"
        };

        public static bool HasBespokeSkillBehavior(string unitId) => BespokeSkillIds.Contains(unitId);
        public const float Char043CommandMarkDamageAmplification = 0f;
        public const float Char036DelayedImpactSeconds = .8f;

        private readonly List<ScheduledSkillAction> scheduledSkillActions = new List<ScheduledSkillAction>();
        private readonly Dictionary<string, int> refreshableSkillGenerations = new Dictionary<string, int>();
        private readonly Dictionary<string, TimedFlatStats> timedFlatStats = new Dictionary<string, TimedFlatStats>();
        private readonly Dictionary<int, List<BespokeDeathTrigger>> bespokeDeathTriggers = new Dictionary<int, List<BespokeDeathTrigger>>();
        private readonly Dictionary<int, Dictionary<int, float>> char004RecentContributors = new Dictionary<int, Dictionary<int, float>>();
        private int nextScheduledSkillOrder;

        private int BeginRefreshableSkill(string key)
        {
            var generation = refreshableSkillGenerations.TryGetValue(key, out var current) ? current + 1 : 1;
            refreshableSkillGenerations[key] = generation;
            return generation;
        }

        private bool IsRefreshableSkillCurrent(string key, int generation) =>
            refreshableSkillGenerations.TryGetValue(key, out var current) && current == generation;

        private void RegisterBespokeDeathTrigger(Combatant target, string key, int generation, Action callback)
        {
            if (!bespokeDeathTriggers.TryGetValue(target.Id, out var triggers))
                bespokeDeathTriggers[target.Id] = triggers = new List<BespokeDeathTrigger>();
            triggers.RemoveAll(trigger => trigger.Key == key);
            triggers.Add(new BespokeDeathTrigger { Key = key, Generation = generation, Callback = callback });
        }

        private void TriggerBespokeDeathEffects(Combatant target)
        {
            if (!bespokeDeathTriggers.TryGetValue(target.Id, out var triggers)) return;
            bespokeDeathTriggers.Remove(target.Id);
            foreach (var trigger in triggers.OrderBy(value => value.Key, StringComparer.Ordinal))
                if (IsRefreshableSkillCurrent(trigger.Key, trigger.Generation)) trigger.Callback?.Invoke();
        }

        private void ScheduleSkillAction(float delay, Action callback)
        {
            scheduledSkillActions.Add(new ScheduledSkillAction
            {
                Remaining = Mathf.Max(0f, delay), Order = nextScheduledSkillOrder++, Callback = callback
            });
        }

        private void UpdateScheduledSkillActions()
        {
            foreach (var unit in units)
            {
                unit.ProtectionAuraRemaining = Mathf.Max(0f, unit.ProtectionAuraRemaining - TickDuration);
                unit.ProtectorId = -1;
                unit.DamageTransferRatio = 0f;
                unit.DamageTransferRemaining = 0f;
            }
            foreach (var protectedUnit in units.Where(unit => unit.Alive))
            {
                var protector = units.Where(unit => unit.Alive && unit.Id != protectedUnit.Id &&
                        unit.Enemy == protectedUnit.Enemy && unit.ProtectionAuraRemaining > 0f &&
                        Chebyshev(unit.Row, unit.Column, protectedUnit.Row, protectedUnit.Column) <= 2)
                    .OrderBy(unit => Chebyshev(unit.Row, unit.Column, protectedUnit.Row, protectedUnit.Column))
                    .ThenBy(unit => unit.Id).FirstOrDefault();
                if (protector == null) continue;
                protectedUnit.ProtectorId = protector.Id;
                protectedUnit.DamageTransferRatio = protector.ProtectionAuraRatio;
                protectedUnit.DamageTransferRemaining = protector.ProtectionAuraRemaining;
            }
            if (scheduledSkillActions.Count == 0) return;
            var ready = new List<ScheduledSkillAction>();
            for (var index = scheduledSkillActions.Count - 1; index >= 0; index--)
            {
                var action = scheduledSkillActions[index];
                action.Remaining -= TickDuration;
                if (action.Remaining > TimerEpsilon) continue;
                scheduledSkillActions.RemoveAt(index);
                ready.Add(action);
            }
            foreach (var action in ready.OrderBy(value => value.Order)) action.Callback?.Invoke();
        }

        private bool ExecuteBespokeSkill(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            if (source == null) return true;
            switch (source.Definition.Id)
            {
                case "char_002": ExecuteChar002(cast, source, primary, power); return true;
                case "char_003": ExecuteChar003(cast, source, primary, power); return true;
                case "char_004": ExecuteChar004(cast, source, primary, power); return true;
                case "char_005": ExecuteChar005(cast, source, primary, power); return true;
                case "char_006": ExecuteChar006(cast, source, power); return true;
                case "char_007": ExecuteChar007(cast, source, power); return true;
                case "char_008": ExecuteChar008(cast, source, primary, power); return true;
                case "char_009": ExecuteChar009(cast, source, primary, power); return true;
                case "char_011": ExecuteChar011(cast, source, power); return true;
                case "char_012": ExecuteChar012(cast, source, primary, power); return true;
                case "char_013": ExecuteChar013(cast, source, primary, power); return true;
                case "char_014": ExecuteChar014(cast, source, primary, power); return true;
                case "char_015": ExecuteChar015(cast, source, primary, power); return true;
                case "char_016": ExecuteChar016(cast, source, primary, power); return true;
                case "char_017": ExecuteChar017(cast, source, primary, power); return true;
                case "char_018": ExecuteChar018(cast, source, power); return true;
                case "char_019": ExecuteChar019(cast, source, primary, power); return true;
                case "char_020": ExecuteChar020(cast, source, primary, power); return true;
                default: return ExecuteBespokeSkill21To50(cast, source, primary, power);
            }
        }

        private float SkillDamage(PendingCast cast, float power) =>
            cast.Spec.Damage(cast.SourceStar, cast.SourceAttack, cast.SourceMagicAttack) * power;

        private IReadOnlyList<Combatant> EnemiesNear(Combatant center, int range) => units
            .Where(unit => unit.Alive && unit.Enemy != center.Enemy &&
                           Chebyshev(center.Row, center.Column, unit.Row, unit.Column) <= range)
            .OrderBy(unit => unit.Id).ToList();

        private IReadOnlyList<Combatant> AlliesNear(Combatant center, int range) => units
            .Where(unit => unit.Alive && unit.Enemy == center.Enemy &&
                           Chebyshev(center.Row, center.Column, unit.Row, unit.Column) <= range)
            .OrderBy(unit => unit.Id).ToList();

        private IReadOnlyList<Combatant> EnemiesNearCell(bool sourceEnemy, int row, int column, int range) => units
            .Where(unit => unit.Alive && unit.Enemy != sourceEnemy && Chebyshev(row, column, unit.Row, unit.Column) <= range)
            .OrderBy(unit => unit.Id).ToList();

        private bool DamageSkill(Combatant source, Combatant target, float raw, DamageType type)
        {
            if (target == null || !target.Alive) return false;
            var wasAlive = target.Alive;
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Skill, source?.Id ?? -1,
                target.Id, SkillDelivery.Direct, type));
            ApplyRawDamage(source, target, raw, type, true, DamageSourceKind.Skill);
            return wasAlive && !target.Alive;
        }

        private float ResolveSkillDamage(Combatant source, Combatant target, float raw, DamageType type)
        {
            if (target == null || !target.Alive) return 0f;
            return ApplyRawDamage(source, target, raw, type, true, DamageSourceKind.Skill);
        }

        private void DamageEffect(Combatant source, Combatant target, float raw, DamageType type, CombatEffectType visualType)
        {
            if (target == null || !target.Alive) return;
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Status, source?.Id ?? -1,
                target.Id, SkillDelivery.Area, type, visualType));
            ApplyRawDamage(source, target, raw, type, false, DamageSourceKind.Effect);
        }

        private void HealSkill(Combatant source, Combatant target, float amount)
        {
            if (target == null || !target.Alive || amount <= 0f) return;
            Heal(target, amount);
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Heal, source?.Id ?? target.Id,
                target.Id, SkillDelivery.Area, DamageType.Magic));
        }

        private void RecordChar004Contribution(Combatant source, Combatant target)
        {
            if (!char004RecentContributors.TryGetValue(target.Id, out var contributors))
                char004RecentContributors[target.Id] = contributors = new Dictionary<int, float>();
            contributors[source.Id] = combatElapsed;
        }

        private void AwardChar004Contributors(Combatant defeated)
        {
            if (!char004RecentContributors.TryGetValue(defeated.Id, out var contributors)) return;
            char004RecentContributors.Remove(defeated.Id);
            foreach (var entry in contributors.Where(entry => combatElapsed - entry.Value <= 6f).OrderBy(entry => entry.Key))
            {
                var contributor = units.FirstOrDefault(unit => unit.Id == entry.Key);
                if (contributor == null || contributor.SkillPermanentAttackStacks >= 30) continue;
                contributor.SkillPermanentAttackStacks++;
                contributor.BonusAttack += 1f;
                if (playerOwners.TryGetValue(contributor.Id, out var owner)) owner.TryGainChar004PersistentAttack();
            }
        }

        private void ApplyVisibleStatus(Combatant source, Combatant target, CombatEffectType type, float value, float duration)
        {
            if (target == null) return;
            target.AddNonStackingEffect(type, value, duration, source?.Id ?? -1);
            VisualEvent?.Invoke(new CombatVisualEvent(IsControlEffect(type) ? CombatVisualEventKind.Control :
                CombatVisualEventKind.Status, source?.Id ?? target.Id, target.Id, SkillDelivery.Area,
                DamageType.Magic, type));
        }

        private void ApplySkillShield(Combatant source, string skillId, float amount, float duration, Action<bool> onExpired = null)
        {
            if (source == null || amount <= 0f) return;
            source.AddOrReplaceSkillShield($"{source.Id}:{skillId}", amount, duration, onExpired);
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Shield, source.Id, source.Id,
                SkillDelivery.Area, DamageType.Magic));
        }

        private void AddTimedFlatStats(Combatant source, Combatant target, float attack, float magic, float physicalDefense,
            float magicDefense, float duration)
        {
            if (target == null) return;
            var key = $"{source?.Id ?? -1}:{target.Id}:{source?.Definition.Id ?? "system"}";
            if (timedFlatStats.TryGetValue(key, out var previous))
            {
                target.BonusAttack -= previous.Attack;
                target.BonusMagicAttack -= previous.Magic;
                target.BonusPhysicalDefense -= previous.PhysicalDefense;
                target.BonusMagicDefense -= previous.MagicDefense;
            }
            var generation = previous == null ? 1 : previous.Generation + 1;
            timedFlatStats[key] = new TimedFlatStats(attack, magic, physicalDefense, magicDefense, generation);
            target.BonusAttack += attack;
            target.BonusMagicAttack += magic;
            target.BonusPhysicalDefense += physicalDefense;
            target.BonusMagicDefense += magicDefense;
            ScheduleSkillAction(duration, () =>
            {
                if (!timedFlatStats.TryGetValue(key, out var current) || current.Generation != generation) return;
                timedFlatStats.Remove(key);
                target.BonusAttack -= attack;
                target.BonusMagicAttack -= magic;
                target.BonusPhysicalDefense -= physicalDefense;
                target.BonusMagicDefense -= magicDefense;
            });
        }

        private void RemoveTimedFlatStats(Combatant source, Combatant target)
        {
            if (target == null) return;
            var key = $"{source?.Id ?? -1}:{target.Id}:{source?.Definition.Id ?? "system"}";
            if (!timedFlatStats.TryGetValue(key, out var current)) return;
            timedFlatStats.Remove(key);
            target.BonusAttack -= current.Attack;
            target.BonusMagicAttack -= current.Magic;
            target.BonusPhysicalDefense -= current.PhysicalDefense;
            target.BonusMagicDefense -= current.MagicDefense;
        }

        private bool TryPush(Combatant source, Combatant target, bool towardSource = false)
        {
            var rowDirection = Math.Sign(target.Row - source.Row);
            var columnDirection = Math.Sign(target.Column - source.Column);
            if (towardSource) { rowDirection = -rowDirection; columnDirection = -columnDirection; }
            var row = target.Row + rowDirection;
            var column = target.Column + columnDirection;
            if (!Inside(row, column) || UnitAt(row, column) != null) return false;
            target.Row = row;
            target.Column = column;
            return true;
        }

        private bool TryPushDirection(Combatant target, int rowDirection, int columnDirection)
        {
            var row = target.Row + Math.Sign(rowDirection);
            var column = target.Column + Math.Sign(columnDirection);
            if (!Inside(row, column) || UnitAt(row, column) != null) return false;
            target.Row = row; target.Column = column;
            return true;
        }

        private void BlinkBehind(Combatant source, Combatant target)
        {
            if (target == null) return;
            var rowDirection = Math.Sign(target.Row - source.Row);
            var columnDirection = Math.Sign(target.Column - source.Column);
            var candidates = new List<(int row, int column)> { (target.Row + rowDirection, target.Column + columnDirection) };
            for (var row = target.Row - 1; row <= target.Row + 1; row++)
            for (var column = target.Column - 1; column <= target.Column + 1; column++)
                candidates.Add((row, column));
            var destination = candidates.Where(cell => Inside(cell.row, cell.column) && UnitAt(cell.row, cell.column) == null)
                .Distinct().OrderBy(cell => Chebyshev(source.Row, source.Column, cell.row, cell.column))
                .ThenBy(cell => CellKey(cell.row, cell.column)).FirstOrDefault();
            if (Inside(destination.row, destination.column) && UnitAt(destination.row, destination.column) == null)
            { source.Row = destination.row; source.Column = destination.column; }
        }

        private IReadOnlyList<Combatant> GridRayTargets(Combatant source, int targetRow, int targetColumn,
            int maximumRange, bool extendToBoardEdge)
        {
            var deltaRow = targetRow - source.Row;
            var deltaColumn = targetColumn - source.Column;
            if (deltaRow == 0 && deltaColumn == 0) return Array.Empty<Combatant>();
            var scale = 1f;
            if (extendToBoardEdge)
            {
                var rowScale = deltaRow > 0 ? (7 - source.Row) / (float)deltaRow : deltaRow < 0 ? source.Row / (float)-deltaRow : float.MaxValue;
                var columnScale = deltaColumn > 0 ? (7 - source.Column) / (float)deltaColumn : deltaColumn < 0 ? source.Column / (float)-deltaColumn : float.MaxValue;
                scale = Mathf.Min(rowScale, columnScale);
            }
            else if (maximumRange > 0)
                scale = Mathf.Min(1f, maximumRange / (float)Mathf.Max(Mathf.Abs(deltaRow), Mathf.Abs(deltaColumn)));
            var endRow = Mathf.Clamp(Mathf.RoundToInt(source.Row + deltaRow * scale), 0, 7);
            var endColumn = Mathf.Clamp(Mathf.RoundToInt(source.Column + deltaColumn * scale), 0, 7);
            var cells = BresenhamCells(source.Row, source.Column, endRow, endColumn);
            return units.Where(unit => unit.Alive && unit.Enemy != source.Enemy && cells.Contains(CellKey(unit.Row, unit.Column)))
                .OrderBy(unit => Chebyshev(source.Row, source.Column, unit.Row, unit.Column)).ThenBy(unit => unit.Id).ToList();
        }

        private static HashSet<int> BresenhamCells(int startRow, int startColumn, int endRow, int endColumn)
        {
            var cells = new HashSet<int>();
            var x = startColumn; var y = startRow;
            var dx = Mathf.Abs(endColumn - startColumn); var sx = startColumn < endColumn ? 1 : -1;
            var dy = -Mathf.Abs(endRow - startRow); var sy = startRow < endRow ? 1 : -1;
            var error = dx + dy;
            while (true)
            {
                if (x != startColumn || y != startRow) cells.Add(CellKey(y, x));
                if (x == endColumn && y == endRow) break;
                var doubled = error * 2;
                if (doubled >= dy) { error += dy; x += sx; }
                if (doubled <= dx) { error += dx; y += sy; }
            }
            return cells;
        }

        private void ExecuteChar002(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            foreach (var enemy in GridRayTargets(source, target.Row, target.Column, 2, false))
                DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
        }

        private void ExecuteChar005(PendingCast cast, Combatant source, Combatant target, float power)
        {
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
            var defense = SkillSpec.StarValue(new[] { 15f, 25f, 45f }, source.Star) * power;
            foreach (var ally in AlliesNear(source, 2)) AddTimedFlatStats(source, ally, 0f, 0f, defense, 0f, 5f);
        }

        private void ExecuteChar006(PendingCast cast, Combatant source, float power)
        {
            HealSkill(source, source, cast.Spec.Healing(source.Star, source.EffectiveAttack, source.EffectiveMagicAttack) * power);
            foreach (var enemy in EnemiesNear(source, 1)) DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
        }

        private void ExecuteChar012(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            foreach (var enemy in GridRayTargets(source, target.Row, target.Column, 2, false))
                DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
            var rowDirection = Math.Sign(target.Row - source.Row);
            var columnDirection = Math.Sign(target.Column - source.Column);
            for (var step = 2; step >= 1; step--)
            {
                var row = source.Row + rowDirection * step;
                var column = source.Column + columnDirection * step;
                if (!Inside(row, column) || UnitAt(row, column) != null) continue;
                source.Row = row; source.Column = column; break;
            }
        }

        private void ExecuteChar015(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            foreach (var enemy in GridRayTargets(source, target.Row, target.Column, 0, true))
                DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
        }

        private void ExecuteChar003(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var hit = SkillDamage(cast, power);
            var killed = false;
            for (var index = 1; index <= 4; index++)
            {
                var hitIndex = index;
                ScheduleSkillAction(index * .2f, () =>
                {
                    if (target.Alive) killed |= DamageSkill(source, target, hit, cast.DamageType);
                    if (hitIndex < 4) return;
                    if (target.Alive)
                    {
                        AddSkillStatus(source, target, CombatEffectType.Bleed, 0f, 4f, source.Id);
                        var bleed = SkillSpec.StarValue(new[] { 20f, 30f, 50f }, source.Star) + source.EffectiveAttack * .10f;
                        for (var tick = 1; tick <= 4; tick++) ScheduleSkillAction(tick, () =>
                        {
                            if (!target.Alive) return;
                            var wasAlive = target.Alive;
                            DamageEffect(source, target, bleed * power, DamageType.Physical, CombatEffectType.Bleed);
                            if (wasAlive && !target.Alive)
                            { source.AddEffect(CombatEffectType.Untargetable, 1f, 1.5f, source.Id); source.CurrentTargetId = -1; }
                        });
                    }
                    if (killed) { source.AddEffect(CombatEffectType.Untargetable, 1f, 1.5f, source.Id); source.CurrentTargetId = -1; }
                });
            }
        }

        private void ExecuteChar004(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
        }

        private void ExecuteChar007(PendingCast cast, Combatant source, float power)
        {
            var shield = cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * power;
            ApplySkillShield(source, "char_007", shield, 4f, remained =>
            {
                if (!remained || !source.Alive) return;
                foreach (var enemy in EnemiesNear(source, 2)) DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
            });
        }

        private void ExecuteChar008(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var key = $"char_008:{source.Id}:{target.Id}";
            var generation = BeginRefreshableSkill(key);
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
            ApplyVisibleStatus(source, target, CombatEffectType.Burn, 0f, 6f);
            var baseTick = SkillSpec.StarValue(new[] { 18f, 27f, 48f }, source.Star) + source.EffectiveMagicAttack * .08f;
            for (var tick = 1; tick <= 12; tick++)
            {
                var multiplier = 1f + Mathf.Min(.80f, .08f * (tick - 1));
                ScheduleSkillAction(tick * .5f, () =>
                {
                    if (target.Alive && IsRefreshableSkillCurrent(key, generation) && target.HasEffectFromSource(CombatEffectType.Burn, source.Id))
                        DamageEffect(source, target, baseTick * multiplier * power, DamageType.Magic, CombatEffectType.Burn);
                });
            }
        }

        private void ExecuteChar009(PendingCast cast, Combatant source, Combatant target, float power)
        {
            var raw = SkillDamage(cast, power);
            var current = target;
            for (var chain = 0; chain < 4 && current != null; chain++)
            {
                var durabilityBefore = current.Health + current.Shield;
                var resolved = ResolveSkillDamage(source, current, raw, cast.DamageType);
                raw = Mathf.Max(0f, resolved - durabilityBefore);
                if (raw <= 0f) break;
                current = units.Where(unit => unit.Alive && unit.Enemy != source.Enemy && unit.Id != current.Id)
                    .OrderBy(unit => Chebyshev(current.Row, current.Column, unit.Row, unit.Column)).ThenBy(unit => unit.Id).FirstOrDefault();
            }
        }

        private void ExecuteChar011(PendingCast cast, Combatant source, float power)
        {
            var star = Mathf.Clamp(source.Star - 1, 0, 2);
            var speed = new[] { .15f, .22f, .35f }[star] * power;
            var flat = new[] { 10f, 18f, 30f }[star] * power;
            foreach (var ally in AlliesNear(source, 2))
            { ApplyVisibleStatus(source, ally, CombatEffectType.AttackSpeedUp, speed, 3f); AddTimedFlatStats(source, ally, flat, flat, 0f, 0f, 3f); }
        }

        private void ExecuteChar013(PendingCast cast, Combatant source, Combatant target, float power)
        {
            var defense = SkillSpec.StarValue(new[] { 25f, 40f, 70f }, source.Star) * power;
            AddTimedFlatStats(source, source, 0f, 0f, defense, defense, 3f);
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
        }

        private void ExecuteChar014(PendingCast cast, Combatant source, Combatant fallback, float power)
        {
            var target = units.Where(unit => IsTargetableEnemy(source, unit) && Chebyshev(source.Row, source.Column, unit.Row, unit.Column) <= 2)
                .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault() ?? fallback;
            if (target == null) return;
            BlinkBehind(source, target);
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
        }

        private void ExecuteChar016(PendingCast cast, Combatant source, Combatant target, float power)
        {
            ApplySkillShield(source, "char_016", cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * power, 5f);
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
            if (target != null && !TryPush(source, target)) ApplyVisibleStatus(source, target, CombatEffectType.Stun, 1f, 1f);
        }

        private void ExecuteChar017(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var sourceRow = source.Row; var sourceColumn = source.Column;
            ForceCharge(source, target);
            foreach (var enemy in units.Where(unit => unit.Alive && unit.Enemy != source.Enemy &&
                         DistanceToSegment(unit.Row, unit.Column, sourceRow, sourceColumn, source.Row, source.Column) < .55f).OrderBy(unit => unit.Id))
                DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
            ApplyVisibleStatus(source, source, CombatEffectType.DamageReduction,
                SkillSpec.StarValue(new[] { .25f, .30f, .40f }, source.Star) * power, 4f);
        }

        private void ExecuteChar018(PendingCast cast, Combatant source, float power)
        {
            var targets = EnemiesNear(source, 1);
            foreach (var enemy in targets) DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
            var perTarget = SkillSpec.StarValue(new[] { 45f, 70f, 120f }, source.Star) + source.EffectiveMagicAttack * .15f;
            HealSkill(source, source, perTarget * Mathf.Min(4, targets.Count) * power);
        }

        private void ExecuteChar019(PendingCast cast, Combatant source, Combatant target, float power)
        {
            var row = target?.Row ?? cast.TargetRow; var column = target?.Column ?? cast.TargetColumn;
            var impactKey = $"char_019-impact:{source.Id}";
            var impactGeneration = BeginRefreshableSkill(impactKey);
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Zone, source.Id, target.Id,
                SkillDelivery.Area, DamageType.Magic, CombatEffectType.Burn));
            ScheduleSkillAction(1.25f, () =>
            {
                if (!IsRefreshableSkillCurrent(impactKey, impactGeneration)) return;
                foreach (var enemy in EnemiesNearCell(source.Enemy, row, column, 1))
                {
                    DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
                    var burnKey = $"char_019-burn:{source.Id}:{enemy.Id}";
                    var burnGeneration = BeginRefreshableSkill(burnKey);
                    ApplyVisibleStatus(source, enemy, CombatEffectType.Burn, 0f, 4f);
                    var burn = SkillSpec.StarValue(new[] { 45f, 70f, 120f }, source.Star) + source.EffectiveMagicAttack * .15f;
                    for (var tick = 1; tick <= 4; tick++) ScheduleSkillAction(tick, () =>
                    {
                        if (enemy.Alive && IsRefreshableSkillCurrent(burnKey, burnGeneration) && enemy.HasEffectFromSource(CombatEffectType.Burn, source.Id))
                            DamageEffect(source, enemy, burn * power, DamageType.Magic, CombatEffectType.Burn);
                    });
                }
            });
        }

        private void ExecuteChar020(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var key = $"char_020:{source.Id}:{target.Id}";
            var generation = BeginRefreshableSkill(key);
            ApplyVisibleStatus(source, target, CombatEffectType.Poison, 0f, 6f);
            var damage = SkillDamage(cast, power);
            var healing = SkillSpec.StarValue(new[] { 35f, 55f, 90f }, source.Star) + source.EffectiveMagicAttack * .15f;
            for (var tick = 1; tick <= 6; tick++) ScheduleSkillAction(tick, () =>
            {
                if (!IsRefreshableSkillCurrent(key, generation) || !target.HasEffectFromSource(CombatEffectType.Poison, source.Id)) return;
                if (target.Alive) DamageEffect(source, target, damage, DamageType.Magic, CombatEffectType.Poison);
                var ally = units.Where(unit => unit.Alive && unit.Enemy == source.Enemy)
                    .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault();
                if (ally != null) HealSkill(source, ally, healing * power);
            });
        }

        private sealed class ScheduledSkillAction
        {
            public float Remaining;
            public int Order;
            public Action Callback;
        }

        private sealed class BespokeDeathTrigger
        {
            public string Key;
            public int Generation;
            public Action Callback;
        }

        private sealed class TimedFlatStats
        {
            public TimedFlatStats(float attack, float magic, float physicalDefense, float magicDefense, int generation)
            { Attack = attack; Magic = magic; PhysicalDefense = physicalDefense; MagicDefense = magicDefense; Generation = generation; }
            public readonly float Attack, Magic, PhysicalDefense, MagicDefense;
            public readonly int Generation;
        }
    }
}
