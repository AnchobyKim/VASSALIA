using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;
using UnityEngine;

namespace Vassalia.Combat
{
    public sealed partial class CombatSimulation
    {
        private bool ExecuteBespokeSkill21To50(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            switch (source.Definition.Id)
            {
                case "char_021": ExecuteChar021(cast, source, power); return true;
                case "char_022": ExecuteChar022(cast, source, primary, power); return true;
                case "char_023": ExecuteChar023(cast, source, primary, power); return true;
                case "char_024": ExecuteChar024(cast, source, primary, power); return true;
                case "char_025": ExecuteChar025(cast, source, primary, power); return true;
                case "char_026": ExecuteChar026(cast, source, power); return true;
                case "char_027": ExecuteChar027(cast, source, primary, power); return true;
                case "char_028": ExecuteChar028(cast, source, power); return true;
                case "char_029": ExecuteChar029(cast, source, primary, power); return true;
                case "char_030": ExecuteChar030(cast, source, power); return true;
                case "char_031": ExecuteChar031(cast, source, power); return true;
                case "char_032": ExecuteChar032(cast, source, primary, power); return true;
                case "char_033": ExecuteChar033(cast, source, primary, power); return true;
                case "char_034": ExecuteChar034(cast, source, power); return true;
                case "char_035": ExecuteChar035(cast, source, primary, power); return true;
                case "char_036": ExecuteChar036(cast, source, power); return true;
                case "char_037": ExecuteChar037(cast, source, primary, power); return true;
                case "char_038": ExecuteChar038(cast, source, primary, power); return true;
                case "char_039": ExecuteChar039(cast, source, primary, power); return true;
                case "char_040": ExecuteChar040(cast, source, power); return true;
                default: return ExecuteBespokeSkill41To50(cast, source, primary, power);
            }
        }

        private IReadOnlyList<Combatant> FrontTargets(Combatant source, Combatant primary, int range)
        {
            if (primary == null) return Array.Empty<Combatant>();
            var forward = new Vector2(primary.Column - source.Column, primary.Row - source.Row).normalized;
            return units.Where(unit => unit.Alive && unit.Enemy != source.Enemy &&
                                      Chebyshev(source.Row, source.Column, unit.Row, unit.Column) <= range &&
                                      Vector2.Dot(forward, new Vector2(unit.Column - source.Column, unit.Row - source.Row)) >= 0f)
                .OrderBy(unit => unit.Id).ToList();
        }

        private void ExecuteChar021(PendingCast cast, Combatant source, float power)
        {
            var speed = SkillSpec.StarValue(new[] { .18f, .27f, .42f }, source.Star) * power;
            foreach (var ally in AlliesNear(source, 2)) ApplyVisibleStatus(source, ally, CombatEffectType.AttackSpeedUp, speed, 5f);
            var damage = SkillDamage(cast, power);
            for (var pulse = 1; pulse <= 3; pulse++) ScheduleSkillAction(pulse, () =>
            { foreach (var enemy in EnemiesNear(source, 2)) DamageSkill(source, enemy, damage, DamageType.Magic); });
        }

        private void ExecuteChar022(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            var shred = SkillSpec.StarValue(new[] { 20f, 30f, 50f }, source.Star) * power;
            foreach (var enemy in FrontTargets(source, primary, 2))
            { DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType); ApplyVisibleStatus(source, enemy, CombatEffectType.FlatArmorDown, shred, 6f); }
        }

        private void ExecuteChar023(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            BlinkBehind(source, target);
            var hit = SkillDamage(cast, power);
            var critical = SkillSpec.StarValue(new[] { .25f, .35f, .50f }, source.Star) * power;
            ScheduleSkillAction(.3f, () => { if (target.Alive) DamageSkill(source, target, hit, cast.DamageType); });
            ScheduleSkillAction(.6f, () =>
            {
                if (target.Alive) DamageSkill(source, target, hit, cast.DamageType);
                source.BonusCriticalChance += critical;
                ScheduleSkillAction(4f, () => source.BonusCriticalChance -= critical);
            });
        }

        private void ExecuteChar024(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var damage = SkillDamage(cast, power);
            var resolvedPrimary = ResolveSkillDamage(source, target, damage, cast.DamageType);
            foreach (var enemy in EnemiesNearCell(source.Enemy, target.Row, target.Column, 1).Where(unit => unit.Id != target.Id))
                DamageSkill(source, enemy, resolvedPrimary * .60f, cast.DamageType);
        }

        private void ExecuteChar025(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            var candidates = units.Where(unit => IsTargetableEnemy(source, unit))
                .OrderBy(unit => unit.Id == primary?.Id ? 0 : 1)
                .ThenBy(unit => primary == null ? 0 : Chebyshev(primary.Row, primary.Column, unit.Row, unit.Column))
                .ThenBy(unit => unit.Id).ToList();
            if (candidates.Count == 0) return;
            var counts = candidates.ToDictionary(unit => unit.Id, _ => 0);
            for (var shot = 0; shot < 8; shot++)
            {
                var target = candidates.FirstOrDefault(unit => unit.Alive && (candidates.Count == 1 || counts[unit.Id] < 4));
                if (target == null) break;
                counts[target.Id]++;
                ScheduleSkillAction((shot + 1) * .25f, () => { if (target.Alive) DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType); });
            }
        }

        private void ExecuteChar026(PendingCast cast, Combatant source, float power)
        {
            ApplySkillShield(source, "char_026", cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * power, 5f);
            foreach (var enemy in EnemiesNear(source, 2)) ApplyVisibleStatus(source, enemy, CombatEffectType.Taunt, 1f, 3f);
            foreach (var enemy in EnemiesNear(source, 1)) DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
        }

        private void ExecuteChar027(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            ForceCharge(source, target);
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
            ApplyVisibleStatus(source, target, CombatEffectType.Stun, 1f, cast.Spec.ResolveEffectDuration(source.Star));
            ApplyVisibleStatus(source, source, CombatEffectType.DamageReduction,
                SkillSpec.StarValue(new[] { .25f, .30f, .40f }, source.Star) * power, 4f);
        }

        private void ExecuteChar028(PendingCast cast, Combatant source, float power)
        {
            for (var shot = 0; shot < 6; shot++) ScheduleSkillAction(shot * .2f, () =>
            {
                var target = units.Where(unit => IsTargetableEnemy(source, unit))
                    .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault();
                if (target != null) DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
            });
        }

        private void ExecuteChar029(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var key = $"char_029:{source.Id}:{target.Id}";
            var generation = BeginRefreshableSkill(key);
            ApplyVisibleStatus(source, target, CombatEffectType.Poison, 0f, 5f);
            var exploded = false;
            Action explode = () =>
            {
                if (exploded) return;
                if (!IsRefreshableSkillCurrent(key, generation)) return;
                exploded = true;
                var explosion = SkillSpec.StarValue(new[] { 230f, 345f, 580f }, source.Star) + source.EffectiveMagicAttack * .90f;
                foreach (var enemy in EnemiesNearCell(source.Enemy, target.Row, target.Column, 1))
                    DamageSkill(source, enemy, explosion * power, DamageType.Magic);
            };
            RegisterBespokeDeathTrigger(target, key, generation, explode);
            for (var tick = 1; tick <= 5; tick++) ScheduleSkillAction(tick, () =>
            {
                if (!IsRefreshableSkillCurrent(key, generation) || !target.HasEffectFromSource(CombatEffectType.Poison, source.Id)) return;
                if (!target.Alive) { explode(); return; }
                DamageEffect(source, target, SkillDamage(cast, power), DamageType.Magic, CombatEffectType.Poison);
                if (!target.Alive) explode();
            });
            ScheduleSkillAction(5f + TickDuration, explode);
        }

        private void ExecuteChar030(PendingCast cast, Combatant source, float power)
        {
            var attack = SkillSpec.StarValue(new[] { 20f, 30f, 45f }, source.Star) * power;
            var defense = SkillSpec.StarValue(new[] { 15f, 25f, 40f }, source.Star) * power;
            var key = $"char_030:{source.Id}";
            var generation = BeginRefreshableSkill(key);
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Zone, source.Id, source.Id,
                SkillDelivery.Area, DamageType.Magic, CombatEffectType.AttackUp));
            Action refreshAura = () =>
            {
                var occupants = AlliesNear(source, 2);
                foreach (var ally in units.Where(unit => unit.Enemy == source.Enemy && !occupants.Contains(unit)))
                    RemoveTimedFlatStats(source, ally);
                foreach (var ally in occupants)
                    AddTimedFlatStats(source, ally, attack, attack, defense, defense, .3f);
            };
            refreshAura();
            for (var step = 1; step < 20; step++) ScheduleSkillAction(step * .25f, () =>
            {
                if (IsRefreshableSkillCurrent(key, generation)) refreshAura();
            });
            ScheduleSkillAction(5f, () =>
            {
                if (!IsRefreshableSkillCurrent(key, generation)) return;
                foreach (var ally in units.Where(unit => unit.Enemy == source.Enemy)) RemoveTimedFlatStats(source, ally);
                foreach (var enemy in EnemiesNear(source, 2)) DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic);
            });
        }

        private void ExecuteChar031(PendingCast cast, Combatant source, float power)
        {
            var targets = units.Where(unit => unit.Alive && unit.Enemy == source.Enemy)
                .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).Take(3).ToList();
            var heal = cast.Spec.Healing(source.Star, source.EffectiveAttack, source.EffectiveMagicAttack) * power;
            foreach (var target in targets)
            {
                target.RemoveHarmfulEffects(1);
                for (var tick = 1; tick <= 4; tick++) ScheduleSkillAction(tick, () => { if (target.Alive) HealSkill(source, target, heal); });
            }
        }

        private void ExecuteChar032(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target != null)
                foreach (var enemy in EnemiesNearCell(source.Enemy, target.Row, target.Column, 1))
                    DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
            var flat = SkillSpec.StarValue(new[] { 15f, 25f, 40f }, source.Star) * power;
            foreach (var ally in units.Where(unit => unit.Alive && unit.Enemy == source.Enemy).OrderBy(unit => unit.Id))
                AddTimedFlatStats(source, ally, flat, flat, 0f, 0f, 5f);
        }

        private void ExecuteChar033(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            var targets = FrontTargets(source, primary, 2);
            foreach (var enemy in targets) DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
            var ratio = SkillSpec.StarValue(new[] { .06f, .09f, .14f }, source.Star) * Mathf.Min(4, targets.Count) * power;
            ApplyVisibleStatus(source, source, CombatEffectType.AttackUp, ratio, 6f);
        }

        private void ExecuteChar034(PendingCast cast, Combatant source, float power)
        {
            var count = new[] { 3, 4, 6 }[Mathf.Clamp(source.Star - 1, 0, 2)];
            var targets = units.Where(unit => IsTargetableEnemy(source, unit))
                .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).Take(count).ToList();
            for (var index = 0; index < targets.Count; index++)
            {
                var captured = targets[index];
                ScheduleSkillAction(index * .2f, () =>
                {
                    var target = captured.Alive ? captured : units.Where(unit => IsTargetableEnemy(source, unit))
                        .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault();
                    if (target == null) return;
                    BlinkBehind(source, target);
                    VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Skill, source.Id, target.Id,
                        SkillDelivery.Charge, cast.DamageType));
                    DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
                });
            }
        }

        private void ExecuteChar035(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            if (primary == null) return;
            var shred = SkillSpec.StarValue(new[] { 25f, 40f, 65f }, source.Star) * power;
            foreach (var enemy in GridRayTargets(source, primary.Row, primary.Column, 0, true))
            { DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType); ApplyVisibleStatus(source, enemy, CombatEffectType.FlatArmorDown, shred, 6f); }
        }

        private void ExecuteChar036(PendingCast cast, Combatant source, float power)
        {
            ApplySkillShield(source, "char_036", cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * power, 5f);
            foreach (var enemy in EnemiesNear(source, 2)) ApplyVisibleStatus(source, enemy, CombatEffectType.Taunt, 1f, 4f);
            ScheduleSkillAction(Char036DelayedImpactSeconds, () =>
            {
                if (!source.Alive) return;
                foreach (var enemy in EnemiesNear(source, 1)) DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
            });
        }

        private void ExecuteChar037(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var startRow = source.Row; var startColumn = source.Column;
            var pushRow = Math.Sign(target.Row - startRow); var pushColumn = Math.Sign(target.Column - startColumn);
            ForceCharge(source, target);
            var victims = units.Where(unit => unit.Alive && unit.Enemy != source.Enemy &&
                          DistanceToSegment(unit.Row, unit.Column, startRow, startColumn, source.Row, source.Column) < .55f)
                .OrderBy(unit => unit.Id).ToList();
            foreach (var enemy in victims)
            {
                DamageSkill(source, enemy, SkillDamage(cast, power), cast.DamageType);
                if (!TryPushDirection(enemy, pushRow, pushColumn)) ApplyVisibleStatus(source, enemy, CombatEffectType.Stun, 1f, 1.25f);
            }
            var defense = SkillSpec.StarValue(new[] { 40f, 60f, 100f }, source.Star) * power;
            AddTimedFlatStats(source, source, 0f, 0f, defense, defense, 5f);
        }

        private void ExecuteChar038(PendingCast cast, Combatant source, Combatant target, float power)
        {
            var row = target?.Row ?? cast.TargetRow; var column = target?.Column ?? cast.TargetColumn;
            ScheduleSkillAction(1.5f, () =>
            { foreach (var enemy in EnemiesNearCell(source.Enemy, row, column, 2)) DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic); });
        }

        private void ExecuteChar039(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var row = target.Row; var column = target.Column;
            var zoneKey = $"char_039:{source.Id}";
            var zoneGeneration = BeginRefreshableSkill(zoneKey);
            foreach (var enemy in units.Where(unit => unit.Enemy != source.Enemy))
                enemy.RemoveEffectFromSource(CombatEffectType.HealingReduction, source.Id);
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Zone, source.Id, target.Id,
                SkillDelivery.Area, DamageType.Magic, CombatEffectType.HealingReduction));
            foreach (var enemy in EnemiesNearCell(source.Enemy, row, column, 2)) DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic);
            var tickDamage = SkillSpec.StarValue(new[] { 55f, 85f, 140f }, source.Star) + source.EffectiveMagicAttack * .20f;
            var reduction = SkillSpec.StarValue(new[] { .40f, .55f, .75f }, source.Star);
            Action refreshOccupants = () =>
            {
                var occupants = EnemiesNearCell(source.Enemy, row, column, 2);
                foreach (var enemy in units.Where(unit => unit.Enemy != source.Enemy && !occupants.Contains(unit)))
                    enemy.RemoveEffectFromSource(CombatEffectType.HealingReduction, source.Id);
                foreach (var enemy in occupants)
                    ApplyVisibleStatus(source, enemy, CombatEffectType.HealingReduction, reduction, .3f);
            };
            refreshOccupants();
            for (var step = 1; step <= 24; step++)
            {
                var capturedStep = step;
                ScheduleSkillAction(step * .25f, () =>
                {
                    if (!IsRefreshableSkillCurrent(zoneKey, zoneGeneration)) return;
                    refreshOccupants();
                    if (capturedStep % 4 != 0) return;
                    foreach (var enemy in EnemiesNearCell(source.Enemy, row, column, 2))
                        DamageSkill(source, enemy, tickDamage * power, DamageType.Magic);
                });
            }
            ScheduleSkillAction(6f, () =>
            {
                if (!IsRefreshableSkillCurrent(zoneKey, zoneGeneration)) return;
                foreach (var enemy in units.Where(unit => unit.Enemy != source.Enemy))
                    enemy.RemoveEffectFromSource(CombatEffectType.HealingReduction, source.Id);
            });
        }

        private void ExecuteChar040(PendingCast cast, Combatant source, float power)
        {
            var targets = EnemiesNear(source, 2);
            foreach (var enemy in targets) DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic);
            var perTarget = cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * power;
            ApplySkillShield(source, "char_040", perTarget * Mathf.Min(5, targets.Count), 5f);
        }

        private bool ExecuteBespokeSkill41To50(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            switch (source.Definition.Id)
            {
                case "char_041": ExecuteChar041(cast, source, power); return true;
                case "char_042": ExecuteChar042(cast, source, power); return true;
                case "char_043": ExecuteChar043(cast, source, primary, power); return true;
                case "char_044": ExecuteChar044(cast, source, primary, power); return true;
                case "char_045": ExecuteChar045(cast, source, primary, power); return true;
                case "char_046": ExecuteChar046(cast, source, power); return true;
                case "char_047": ExecuteChar047(cast, source, primary, power); return true;
                case "char_048": ExecuteChar048(cast, source, primary, power); return true;
                case "char_049": ExecuteChar049(cast, source, primary, power); return true;
                case "char_050": ExecuteChar050(cast, source, power); return true;
                default: return false;
            }
        }

        private void ExecuteChar041(PendingCast cast, Combatant source, float power)
        {
            source.Health = Mathf.Max(1f, source.Health - source.Health * .10f);
            var heal = cast.Spec.Healing(source.Star, source.EffectiveAttack, source.EffectiveMagicAttack) * power;
            var flat = SkillSpec.StarValue(new[] { 20f, 35f, 55f }, source.Star) * power;
            foreach (var ally in AlliesNear(source, 2)) { HealSkill(source, ally, heal); AddTimedFlatStats(source, ally, flat, flat, 0f, 0f, 6f); }
            foreach (var enemy in EnemiesNear(source, 2)) DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic);
        }

        private void ExecuteChar042(PendingCast cast, Combatant source, float power)
        {
            var ally = units.Where(unit => unit.Alive && unit.Enemy == source.Enemy)
                .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault();
            if (ally == null) return;
            var key = $"char_042:{source.Id}";
            var generation = BeginRefreshableSkill(key);
            foreach (var friendly in units.Where(unit => unit.Enemy == source.Enemy))
                friendly.RemoveEffectsFromSource(source.Id);
            ApplyVisibleStatus(source, ally, CombatEffectType.Mark, 0f, 5f);
            var heal = cast.Spec.Healing(source.Star, source.EffectiveAttack, source.EffectiveMagicAttack) * power;
            var damage = SkillDamage(cast, power);
            for (var tick = 1; tick <= 5; tick++) ScheduleSkillAction(tick, () =>
            {
                if (!ally.Alive || !IsRefreshableSkillCurrent(key, generation) || !ally.HasEffectFromSource(CombatEffectType.Mark, source.Id)) return;
                HealSkill(source, ally, heal);
                var enemy = units.Where(unit => IsTargetableEnemy(ally, unit))
                    .OrderBy(unit => Chebyshev(ally.Row, ally.Column, unit.Row, unit.Column)).ThenBy(unit => unit.Id).FirstOrDefault();
                if (enemy != null) DamageSkill(source, enemy, damage, DamageType.Magic);
            });
        }

        private void ExecuteChar043(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            DamageSkill(source, target, SkillDamage(cast, power), cast.DamageType);
            foreach (var enemy in units.Where(unit => unit.Enemy != source.Enemy))
                enemy.RemoveEffectFromSource(CombatEffectType.CommandMark, source.Id);
            ApplyVisibleStatus(source, target, CombatEffectType.CommandMark, Char043CommandMarkDamageAmplification, 6f);
            var speed = SkillSpec.StarValue(new[] { .15f, .22f, .35f }, source.Star) * power;
            foreach (var ally in units.Where(unit => unit.Alive && unit.Enemy == source.Enemy).OrderBy(unit => unit.Id))
            {
                ApplyVisibleStatus(source, ally, CombatEffectType.MoveSpeedUp, .25f * power, 6f);
                ApplyVisibleStatus(source, ally, CombatEffectType.AttackSpeedUp, speed, 6f);
            }
        }

        private void ExecuteChar044(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            var killed = false;
            foreach (var target in FrontTargets(source, primary, 2))
            {
                var missing = 1f - target.Health / target.MaxHealth;
                var bonus = Mathf.Min(.60f, missing / .70f * .60f);
                killed |= DamageSkill(source, target, SkillDamage(cast, power) * (1f + bonus), cast.DamageType);
            }
            if (killed) HealSkill(source, source, source.MaxHealth * SkillSpec.StarValue(new[] { .25f, .35f, .50f }, source.Star) * power);
        }

        private void ExecuteChar045(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var distance = Chebyshev(source.Row, source.Column, target.Row, target.Column);
            var bonus = Mathf.Min(.60f, Mathf.Max(0, distance - 1) * .12f);
            var damage = SkillDamage(cast, power) * (1f + bonus);
            foreach (var enemy in units.Where(unit => unit.Alive && unit.Enemy != source.Enemy &&
                         DistanceToSegment(unit.Row, unit.Column, source.Row, source.Column, target.Row, target.Column) < .55f).OrderBy(unit => unit.Id))
                DamageSkill(source, enemy, damage, cast.DamageType);
        }

        private void ExecuteChar046(PendingCast cast, Combatant source, float power)
        {
            ApplySkillShield(source, "char_046", cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * power, 6f);
            foreach (var enemy in EnemiesNear(source, 3)) ApplyVisibleStatus(source, enemy, CombatEffectType.Taunt, 1f, 4f);
            var transfer = SkillSpec.StarValue(new[] { .40f, .50f, .65f }, source.Star) * power;
            source.ProtectionAuraRemaining = 6f;
            source.ProtectionAuraRatio = transfer;
            foreach (var ally in AlliesNear(source, 2).Where(unit => unit.Id != source.Id))
            { ally.ProtectorId = source.Id; ally.DamageTransferRatio = transfer; ally.DamageTransferRemaining = 6f; }
            ApplyVisibleStatus(source, source, CombatEffectType.DamageReduction,
                SkillSpec.StarValue(new[] { .35f, .45f, .60f }, source.Star) * power, 6f);
        }

        private void ExecuteChar047(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var centerRow = target.Row; var centerColumn = target.Column;
            BlinkBehind(source, target);
            var victims = EnemiesNearCell(source.Enemy, centerRow, centerColumn, 2);
            foreach (var enemy in victims)
            {
                DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic);
                var row = enemy.Row + Math.Sign(centerRow - enemy.Row);
                var column = enemy.Column + Math.Sign(centerColumn - enemy.Column);
                if (Inside(row, column) && UnitAt(row, column) == null) { enemy.Row = row; enemy.Column = column; }
            }
            var shield = cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * Mathf.Min(5, victims.Count) * power;
            ApplySkillShield(source, "char_047", shield, 6f);
        }

        private void ExecuteChar048(PendingCast cast, Combatant source, Combatant target, float power)
        {
            if (target == null) return;
            var victims = EnemiesNearCell(source.Enemy, target.Row, target.Column, 2);
            foreach (var enemy in victims) DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic);
            source.BonusMagicAttack += SkillSpec.StarValue(new[] { 12f, 18f, 30f }, source.Star) * Mathf.Min(5, victims.Count) * power;
        }

        private void ExecuteChar049(PendingCast cast, Combatant source, Combatant primary, float power)
        {
            ApplySkillShield(source, "char_049", cast.Spec.Shielding(source.Star, source.EffectiveMagicAttack, source.MaxHealth) * power, 6f);
            var shred = SkillSpec.StarValue(new[] { 30f, 45f, 70f }, source.Star) * power;
            foreach (var enemy in FrontTargets(source, primary, 3))
            { DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic); ApplyVisibleStatus(source, enemy, CombatEffectType.FlatMagicDefenseDown, shred, 8f); }
        }

        private void ExecuteChar050(PendingCast cast, Combatant source, float power)
        {
            var cleanse = source.Star >= 3 ? 2 : 1;
            var heal = cast.Spec.Healing(source.Star, source.EffectiveAttack, source.EffectiveMagicAttack) * power;
            foreach (var ally in units.Where(unit => unit.Alive && unit.Enemy == source.Enemy).OrderBy(unit => unit.Id))
            { ally.RemoveHarmfulEffects(cleanse); HealSkill(source, ally, heal); }
            var reduction = SkillSpec.StarValue(new[] { .20f, .30f, .50f }, source.Star) * power;
            foreach (var enemy in units.Where(unit => unit.Alive && unit.Enemy != source.Enemy).OrderBy(unit => unit.Id))
            { DamageSkill(source, enemy, SkillDamage(cast, power), DamageType.Magic); ApplyVisibleStatus(source, enemy, CombatEffectType.AttackDown, reduction, 6f); }
        }
    }
}
