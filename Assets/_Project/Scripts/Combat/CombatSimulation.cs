using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;
using Vassalia.Run;
using UnityEngine;

namespace Vassalia.Combat
{
    internal enum DamageSourceKind { Basic, Skill, Effect }

    public sealed partial class CombatSimulation
    {
        public const float TickDuration = 0.25f;
        public const float MovementCooldownTickDuration = 0.01f;
        private const float TimerEpsilon = 0.000001f;
        private const float StalemateSeconds = 10f;
        private const float DefaultEquipmentDebuffDuration = 3f;
        private const int PlayerFrontRow = 4;
        private const int PlayerBackRow = 7;
        private const int EquipmentPhysicalBreakSource = -9001;
        private const int EquipmentMagicBreakSource = -9002;
        private static readonly (int row, int column)[] Directions =
        {
            (1,0), (1,-1), (1,1), (0,-1), (0,1), (-1,-1), (-1,1), (-1,0)
        };

        private readonly RunRandom random;
        private readonly List<Combatant> units = new List<Combatant>();
        private readonly List<PendingHit> pendingHits = new List<PendingHit>();
        private readonly List<PendingCast> pendingCasts = new List<PendingCast>();
        private float accumulated;
        private float movementCooldownAccumulated;
        private float noProgressTime;
        private float lowestPlayerDurability;
        private float lowestEnemyDurability;
        private int lastPlayerLiving;
        private int lastEnemyLiving;
        private readonly HashSet<string> talismans;
        private readonly HashSet<int> killManaGranted = new HashSet<int>();
        private readonly HashSet<int> brokenShieldManaGranted = new HashSet<int>();
        private readonly HashSet<int> emergencyShieldGranted = new HashSet<int>();
        private readonly HashSet<int> firstCritManaGranted = new HashSet<int>();
        private readonly Dictionary<int, float> previousShields = new Dictionary<int, float>();
        private float combatElapsed;
        private float heartManaAccumulator;
        private readonly HashSet<int> heartUnitIds = new HashSet<int>();
        private int alliedBasicHitCount;
        private bool firstAllyDeathHandled, firstEnemyDeathHandled, longBattleTriggered;
        private bool firstSkillRepeated, firstEnemySkillHitHandled, firstStatusExtended;
        private int firstSkillCasterId = -1;
        private SynergySnapshot playerSynergies;
        private SynergySnapshot enemySynergies;
        private float talismanSecondAccumulator;
        private readonly HashSet<int> spellwardProtected = new HashSet<int>();
        private readonly HashSet<int> cleansingUsed = new HashSet<int>();
        private readonly HashSet<int> ancientRefunded = new HashSet<int>();
        private readonly HashSet<int> elementalistFirstCast = new HashSet<int>();
        private readonly HashSet<int> revivedUnits = new HashSet<int>();
        private readonly Dictionary<int, int> warriorBonusAttacks = new Dictionary<int, int>();
        private int necromancerRevives, shamanStacks;
        private int bountyTargetId = -1;
        private readonly int playerStartingGold;
        private readonly bool protectLastPlayerAtTenPercent;
        private readonly Dictionary<int, OwnedUnit> playerOwners = new Dictionary<int, OwnedUnit>();

        public event Action<CombatVisualEvent> VisualEvent;

        public CombatSimulation(int seed, IEnumerable<OwnedUnit> players, IReadOnlyList<UnitDefinition> enemies,
            float playerStartingDamageRatio = 0f, IEnumerable<RelicDefinition> relics = null,
            int playerGold = int.MaxValue, bool protectLastPlayerAtTenPercent = false, string virtualSynergyTag = null)
            : this(seed, players, (enemies ?? Array.Empty<UnitDefinition>()).Select((unit, index) =>
                new EnemyCombatantSeed(unit, 1, (EnemyBoardCoordinate)(index / 8 * 8 + (index * 2 + 1) % 8))).ToList(),
                playerStartingDamageRatio, relics, playerGold, protectLastPlayerAtTenPercent, virtualSynergyTag)
        {
        }

        public CombatSimulation(int seed, IEnumerable<OwnedUnit> players, IReadOnlyList<EnemyCombatantSeed> enemies,
            float playerStartingDamageRatio = 0f, IEnumerable<RelicDefinition> relics = null,
            int playerGold = int.MaxValue, bool protectLastPlayerAtTenPercent = false, string virtualSynergyTag = null)
        {
            enemies ??= Array.Empty<EnemyCombatantSeed>();
            random = new RunRandom(seed);
            playerStartingGold = playerGold;
            this.protectLastPlayerAtTenPercent = protectLastPlayerAtTenPercent;
            talismans = new HashSet<string>((relics ?? Enumerable.Empty<RelicDefinition>()).Select(relic => relic.EffectKey),
                StringComparer.Ordinal);
            var deployed = players.Where(unit => unit.Zone == PlacementZone.Board).ToList();
            var emptyThrone = (relics ?? Enumerable.Empty<RelicDefinition>()).Any(relic => relic.Id == "empty_throne");
            playerSynergies = SynergySnapshot.Create(deployed.Select(unit => unit.Definition), virtualSynergyTag);
            enemySynergies = SynergySnapshot.Create(enemies.Select(enemy => enemy.Definition));
            foreach (var owned in deployed)
            {
                playerOwners[owned.InstanceId] = owned;
                var combatant = new Combatant(owned.InstanceId, owned.Definition, owned.Star, false,
                    7 - owned.Slot / 8, owned.Slot % 8, playerSynergies.BonusesFor(owned.Definition), owned.Equipment);
                if (emptyThrone) combatant.ScaleMaxHealth(.9f);
                combatant.SkillPermanentAttackStacks = owned.Char004PersistentAttackBonus;
                combatant.BonusAttack += owned.Char004PersistentAttackBonus;
                combatant.Health *= Mathf.Clamp01(1f - playerStartingDamageRatio);
                units.Add(combatant);
            }

            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                units.Add(new Combatant(10000 + i, enemy.Definition, enemy.Star, true, enemy.Row, enemy.Column,
                    enemySynergies.BonusesFor(enemy.Definition), enemy.Equipment));
            }

            ApplyVanguardOpeningShields();

            if (HasTalisman("bounty_register") && enemies.Count > 0)
                bountyTargetId = 10000 + random.Range(0, enemies.Count);

            ApplyTalismanOpeningEffects(playerSynergies, enemySynergies);

            lowestPlayerDurability = TeamDurability(false);
            lowestEnemyDurability = TeamDurability(true);
            lastPlayerLiving = LivingCount(false);
            lastEnemyLiving = LivingCount(true);
        }

        private bool HasTalisman(string id) => talismans.Contains(id);

        private void ApplyVanguardOpeningShields()
        {
            foreach (var unit in units.Where(candidate => candidate.Definition.Jobs.Contains("Vanguard")))
            {
                var tier = (unit.Enemy ? enemySynergies : playerSynergies).Tier("Vanguard");
                if (tier > 0) unit.AddTimedShield(unit.MaxHealth * new[] { .12f, .22f, .30f }[tier - 1], 8f, true);
            }
        }

        public IReadOnlyList<Combatant> Units => units;
        public bool IsComplete { get; private set; }
        public bool PlayerWon { get; private set; }
        public bool Stalemate { get; private set; }
        public bool BountyKilled { get; private set; }

        public void Update(float deltaTime)
        {
            if (IsComplete) return;
            var remaining = Mathf.Max(0f, deltaTime);
            while (remaining > 0f && !IsComplete)
            {
                var untilCombatTick = TickDuration - accumulated;
                var untilMovementCooldownTick = MovementCooldownTickDuration - movementCooldownAccumulated;
                var step = Mathf.Min(remaining, Mathf.Min(untilCombatTick, untilMovementCooldownTick));
                accumulated += step;
                movementCooldownAccumulated += step;
                remaining -= step;

                if (movementCooldownAccumulated + TimerEpsilon >= MovementCooldownTickDuration)
                {
                    movementCooldownAccumulated = Mathf.Max(0f,
                        movementCooldownAccumulated - MovementCooldownTickDuration);
                    UpdateMovementCooldowns();
                }

                if (accumulated + TimerEpsilon >= TickDuration)
                {
                    accumulated = Mathf.Max(0f, accumulated - TickDuration);
                    Tick();
                }
            }
        }

        private void UpdateMovementCooldowns()
        {
            foreach (var unit in units.Where(candidate => candidate.Alive))
            {
                unit.MoveCooldown = Mathf.Max(0f, unit.MoveCooldown - MovementCooldownTickDuration);
            }
        }

        private void ApplyTalismanOpeningEffects(SynergySnapshot playerSynergies, SynergySnapshot enemySynergies)
        {
            var allies = units.Where(unit => !unit.Enemy).OrderBy(unit => unit.Id).ToList();
            var enemies = units.Where(unit => unit.Enemy).OrderBy(unit => unit.Id).ToList();
            if (allies.Count == 0) return;
            int AdjacentCount(Combatant unit) => allies.Count(other => other.Id != unit.Id &&
                Chebyshev(unit.Row, unit.Column, other.Row, other.Column) <= 1);
            bool AdjacentToTag(Combatant unit, string tag, bool lineage) => allies.Any(other => other.Id != unit.Id &&
                Chebyshev(unit.Row, unit.Column, other.Row, other.Column) <= 1 &&
                (lineage ? other.Definition.Lineages.Contains(tag) : other.Definition.Jobs.Contains(tag)));

            var distinctStars = allies.Select(unit => unit.Star).Distinct().Count();
            var missing = Mathf.Clamp(enemies.Count - allies.Count, 0, 2);
            var shieldwallUnits = HasTalisman("shieldwall_blueprint")
                ? FindShieldwallUnits(allies)
                : new HashSet<int>();
            foreach (var ally in allies)
            {
                var adjacent = AdjacentCount(ally);
                if (HasTalisman("empty_purse_courage") && playerStartingGold <= 5)
                    ally.AddTimedShield(ally.MaxHealth * .12f, 8f);
                if (HasTalisman("frontline_banner") && ally.Row == PlayerFrontRow) ally.AddTimedShield(ally.MaxHealth * .10f, 8f);
                if (HasTalisman("backline_mana_lantern") && ally.Row == PlayerBackRow) GainMana(ally, 15f);
                if (HasTalisman("loners_badge") && adjacent == 0) ally.AddEffect(CombatEffectType.AttackSpeedUp, .20f, 999f, -31);
                if (HasTalisman("paired_knot") && adjacent == 1) ally.AddEffect(CombatEffectType.DamageReduction, .10f, 999f, -34);
                if (shieldwallUnits.Contains(ally.Id))
                    ally.BonusPhysicalDefense += 15f;
                if (HasTalisman("arcane_chorus_score") && allies.Count(other => other.Column == ally.Column) >= 3)
                    ally.BonusMagicAttack += ally.MagicAttack * .15f;
                if (HasTalisman("corner_scope") && ally.Row == PlayerBackRow &&
                    (ally.Column == 0 || ally.Column == 7)) { ally.BonusRange += 1; ally.DamageDealtBonus += .08f; }
                if (HasTalisman("open_lane_map") && allies.Count(other => other.Column == ally.Column) == 1)
                { ally.BonusMovementSpeed += .25f; ally.BonusCriticalChance += .10f; }
                if (HasTalisman("opening_drumstick")) ally.AddEffect(CombatEffectType.AttackSpeedUp, .15f, 5f, -43);
                if (HasTalisman("starlight_sample_board")) ally.DamageDealtBonus += .04f * distinctStars;
                if (HasTalisman("underdog_pennant") && missing > 0) ally.ScaleMaxHealth(1f + .10f * missing);
                if (HasTalisman("beastkin_sachet") && ally.Definition.Lineages.Contains("Beastkin") &&
                    AdjacentToTag(ally, "Beastkin", true)) ally.AddEffect(CombatEffectType.DamageReduction, .10f, 999f, -66);
                if (HasTalisman("commanders_field_flag") && AdjacentToTag(ally, "Commander", false)) ally.ScaleMaxHealth(1.08f);
            }

            if (HasTalisman("heart_of_formation"))
                foreach (var ally in allies.Where(unit => (unit.Row == 5 || unit.Row == 6) &&
                             (unit.Column == 3 || unit.Column == 4))) heartUnitIds.Add(ally.Id);
            if (HasTalisman("wedge_formation_crest"))
            {
                var point = allies.OrderBy(unit => unit.Row).ThenBy(unit => Mathf.Abs(unit.Column - 3.5f)).ThenBy(unit => unit.Id).First();
                point.Shield += point.MaxHealth * .20f;
                foreach (var follower in allies.Where(unit => unit.Row == point.Row + 1 &&
                             Mathf.Abs(unit.Column - point.Column) <= 1).OrderBy(unit => unit.Id).Take(2))
                    follower.AddEffect(CombatEffectType.AttackSpeedUp, .20f, 999f, -39);
            }
            if (HasTalisman("guardian_crest"))
                foreach (var guardian in allies.Where(unit => unit.Definition.Jobs.Contains("Guardian")))
                    foreach (var ally in allies.Where(unit => !unit.Definition.Jobs.Contains("Guardian") &&
                                 Chebyshev(unit.Row, unit.Column, guardian.Row, guardian.Column) <= 1))
                        ally.Shield += ally.MaxHealth * .08f;

            var darkElfTier = playerSynergies.Tier("Dark Elf");
            var markCount = darkElfTier == 0 ? 0 : new[] { 1, 3, 5 }[darkElfTier - 1];
            if (HasTalisman("darkmoon_wax_seal") && darkElfTier > 0) markCount++;
            var markValue = darkElfTier == 0 ? 0f : new[] { .20f, .30f, .50f }[darkElfTier - 1];
            foreach (var enemy in enemies.Take(markCount)) enemy.AddEffect(CombatEffectType.Mark, markValue, 999f, -65);

            var fallenTier = playerSynergies.Tier("Fallen");
            if (fallenTier > 0)
            {
                var count = fallenTier == 1 ? 1 : 2;
                var ratio = fallenTier == 1 ? .20f : .50f;
                foreach (var enemy in enemies.Take(count)) enemy.Health = Mathf.Max(1f, enemy.Health * (1f - ratio));
                if (HasTalisman("broken_black_feather"))
                    foreach (var fallen in allies.Where(unit => unit.Definition.Lineages.Contains("Fallen"))) GainMana(fallen, 15f);
            }

            foreach (var ally in allies)
            {
                previousShields[ally.Id] = ally.Shield;
            }
        }

        private static HashSet<int> FindShieldwallUnits(IEnumerable<Combatant> allies)
        {
            var result = new HashSet<int>();
            foreach (var row in allies.GroupBy(unit => unit.Row))
            {
                var ordered = row.OrderBy(unit => unit.Column).ThenBy(unit => unit.Id).ToList();
                var segmentStart = 0;
                for (var index = 1; index <= ordered.Count; index++)
                {
                    var continues = index < ordered.Count && ordered[index].Column == ordered[index - 1].Column + 1;
                    if (continues) continue;
                    if (index - segmentStart >= 3)
                        for (var member = segmentStart; member < index; member++) result.Add(ordered[member].Id);
                    segmentStart = index;
                }
            }
            return result;
        }

        private void Tick()
        {
            combatElapsed += TickDuration;
            UpdateEffects();
            UpdateTalismanEffects();
            ResolvePendingHits();
            UpdateScheduledSkillActions();
            ResolvePendingCasts();
            foreach (var caster in units.Where(unit => unit.Casting && unit.ActionLocked).ToList()) CancelWindup(caster);
            if (CheckElimination()) return;

            var movers = new List<(Combatant unit, Combatant target)>();
            foreach (var unit in units.Where(candidate => candidate.Alive).OrderBy(candidate => candidate.Id))
            {
                unit.AttackCooldown = Mathf.Max(0f, unit.AttackCooldown - TickDuration);
                unit.TankManaCooldown = Mathf.Max(0f, unit.TankManaCooldown - TickDuration);
                unit.EquipmentTriggerCooldown = Mathf.Max(0f, unit.EquipmentTriggerCooldown - TickDuration);
                if (unit.ActionLocked) continue;

                var requiredMana = !unit.Enemy && HasTalisman("precision_gear") && firstSkillCasterId < 0
                    ? Mathf.Max(0f, unit.MaxMana - 10f) : unit.MaxMana;
                unit.RequiredManaForNextCast = requiredMana;
                if (unit.Mana >= requiredMana && !unit.HasEffect(CombatEffectType.Silence))
                {
                    BeginSkill(unit);
                    continue;
                }

                var target = AcquireOrKeepTarget(unit);
                if (target == null) continue;
                var distance = Chebyshev(unit.Row, unit.Column, target.Row, target.Column);
                if (distance <= unit.EffectiveAttackRange)
                {
                    if (unit.AttackCooldown <= 0f && !unit.HasEffect(CombatEffectType.Disarm)) Attack(unit, target);
                }
                else if (unit.MoveCooldown <= 0f && !unit.HasEffect(CombatEffectType.Root))
                {
                    movers.Add((unit, target));
                }
            }

            ResolveReservedMovement(movers);
            if (CheckElimination()) return;
            UpdateStalemate();
        }

        private void UpdateTalismanEffects()
        {
            var allies = units.Where(unit => unit.Alive && !unit.Enemy).ToList();
            if (!longBattleTriggered && combatElapsed >= 15f && HasTalisman("long_battle_hourglass"))
            {
                longBattleTriggered = true;
                foreach (var ally in allies) ally.DamageDealtBonus += .15f;
            }
            heartManaAccumulator += TickDuration;
            if (heartManaAccumulator >= 2f)
            {
                heartManaAccumulator -= 2f;
                foreach (var heart in allies.Where(unit => heartUnitIds.Contains(unit.Id))) GainMana(heart, 4f);
            }
            talismanSecondAccumulator += TickDuration;
            if (talismanSecondAccumulator >= 1f)
            {
                talismanSecondAccumulator -= 1f;
                var treantTier = playerSynergies.Tier("Treant");
                if (treantTier > 0)
                    foreach (var treant in allies.Where(unit => unit.Definition.Lineages.Contains("Treant")))
                    {
                        if (treant.Health >= treant.MaxHealth - .01f) GainMana(treant, new[] { 2f, 4f, 6f }[treantTier - 1] +
                            (HasTalisman("worldtree_dew_vial") ? 2f : 0f));
                        else Heal(treant, treant.MaxHealth * new[] { .01f, .02f, .04f }[treantTier - 1]);
                    }
            }

            if (HasTalisman("minor_demon_lord_decree"))
            {
                foreach (var ally in allies) ally.RemoveEffectsFromSource(-70);
                if (allies.Any(unit => unit.Definition.Lineages.Contains("Demon Lord")))
                {
                    var demon = allies.Where(unit => unit.Definition.Lineages.Contains("Demon"))
                        .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault();
                    demon?.AddEffect(CombatEffectType.DamageReduction, .15f, .5f, -70);
                }
            }

            foreach (var unit in units.Where(candidate => candidate.Alive))
            {
                if (unit.VanguardShieldEnded && !unit.VanguardShieldTriggered)
                {
                    unit.VanguardShieldTriggered = true;
                    var tier = (unit.Enemy ? enemySynergies : playerSynergies).Tier("Vanguard");
                    if (tier > 0) unit.AddEffect(CombatEffectType.AttackUp,
                        new[] { .10f, .15f, .20f }[tier - 1], 999f, -720);
                    if (!unit.Enemy && HasTalisman("broken_vanguard_spear"))
                        unit.AddEffect(CombatEffectType.AttackSpeedUp, .20f, 999f, -72);
                }
                if (unit.Enemy) continue;
                var ally = unit;
                previousShields.TryGetValue(ally.Id, out var previous);
                if (previous > 0f && ally.Shield <= 0f)
                {
                    if (HasTalisman("cracked_guardstone") && brokenShieldManaGranted.Add(ally.Id)) GainMana(ally, 15f);
                }
                previousShields[ally.Id] = ally.Shield;
            }
            if (HasTalisman("emergency_flare"))
                foreach (var target in allies.Where(unit => unit.Health <= unit.MaxHealth * .30f && !emergencyShieldGranted.Contains(unit.Id)))
                { emergencyShieldGranted.Add(target.Id); target.Shield += target.MaxHealth * .15f; }
        }

        private void UpdateEffects()
        {
            foreach (var unit in units.Where(value => value.Alive))
            {
                unit.EquipmentSecondAccumulator += TickDuration;
                unit.EquipmentAuraAccumulator += TickDuration;
                unit.UpdateTimedShield(TickDuration);
                while (unit.EquipmentSecondAccumulator + TimerEpsilon >= 1f)
                {
                    unit.EquipmentSecondAccumulator -= 1f;
                    if (unit.HasEquipment(EquipmentEffectKind.MissingHealthRegen))
                        Heal(unit, (unit.MaxHealth - unit.Health) * .03f * unit.EquipmentCount(EquipmentEffectKind.MissingHealthRegen));
                    if (unit.HasEquipment(EquipmentEffectKind.ManaPerSecond))
                        GainMana(unit, 2f * unit.EquipmentCount(EquipmentEffectKind.ManaPerSecond));
                }
                while (unit.EquipmentAuraAccumulator + TimerEpsilon >= .5f)
                {
                    unit.EquipmentAuraAccumulator -= .5f;
                    if (unit.HasEquipment(EquipmentEffectKind.HealingReductionAura))
                        foreach (var enemy in units.Where(target => target.Alive && target.Enemy != unit.Enemy &&
                                     Chebyshev(unit.Row, unit.Column, target.Row, target.Column) <= 2))
                            enemy.AddEffect(CombatEffectType.HealingReduction, .5f, 1f, unit.Id);
                }
                var interrupted = unit.ActionLocked;
                unit.UpdateEffects(TickDuration, effect =>
                {
                    if (effect.Type == CombatEffectType.Bleed || effect.Type == CombatEffectType.Poison || effect.Type == CombatEffectType.Burn)
                    {
                        effect.TickAccumulator += TickDuration;
                        while (effect.TickAccumulator >= .5f && unit.Alive)
                        {
                            effect.TickAccumulator -= .5f;
                            ApplyRawDamage(null, unit, effect.Value, effect.Type == CombatEffectType.Poison ? DamageType.Magic : DamageType.Physical, false, DamageSourceKind.Effect);
                        }
                    }
                });
                if (!interrupted && unit.ActionLocked) CancelWindup(unit);
            }
        }

        private void BeginSkill(Combatant source)
        {
            var spec = CombatSkillCatalog.Get(source.Definition.Id);
            if (spec == null) return;
            var target = SelectSkillTarget(source, spec.Target);
            if (target == null && spec.Target != SkillTargetMode.Self && spec.Target != SkillTargetMode.AllUnits) return;
            if (!source.Enemy && firstSkillCasterId < 0) firstSkillCasterId = source.Id;
            if (!source.Enemy && HasTalisman("surplus_mana_battery"))
            {
                var excess = Mathf.Max(0f, source.Mana - source.MaxMana);
                var ratio = Mathf.Min(.10f, Mathf.Floor(excess / 5f) * .01f);
                if (ratio > 0f) source.Shield += source.MaxHealth * ratio;
            }
            source.Mana = 0f;
            if (source.HasEffect(CombatEffectType.Stealth)) source.RemoveEffects(CombatEffectType.Stealth);
            source.Casting = true;
            source.CastSerial++;
            pendingCasts.Add(new PendingCast(source, target, spec));
        }

        private void CancelWindup(Combatant source)
        {
            for (var i = pendingCasts.Count - 1; i >= 0; i--)
            {
                if (pendingCasts[i].SourceId != source.Id || pendingCasts[i].Confirmed) continue;
                pendingCasts.RemoveAt(i);
                source.Casting = false;
                source.Mana = Mathf.Min(source.MaxMana, source.Mana + source.MaxMana * .10f);
            }
        }

        private void ResolvePendingCasts()
        {
            var ready = new List<PendingCast>();
            for (var i = pendingCasts.Count - 1; i >= 0; i--)
            {
                var cast = pendingCasts[i];
                cast.Delay -= TickDuration;
                if (cast.Delay > 0f) { pendingCasts[i] = cast; continue; }
                pendingCasts.RemoveAt(i);
                ready.Add(cast);
            }
            foreach (var cast in ready.OrderBy(value => value.SourceEnemy).ThenBy(value => value.SourceId))
            {
                var source = units.FirstOrDefault(unit => unit.Id == cast.SourceId);
                if (source != null)
                {
                    source.Casting = false;
                    source.Mana = Mathf.Min(source.MaxMana, source.StoredMana);
                    source.StoredMana = Mathf.Max(0f, source.StoredMana - source.Mana);
                }
                ExecuteSkill(cast, source);
                if (CheckElimination()) return;
            }
        }

        private void ExecuteSkill(PendingCast cast, Combatant source, float power = 1f, bool repeated = false)
        {
            var primary = units.FirstOrDefault(unit => unit.Id == cast.TargetId && unit.Alive);
            if (cast.Spec.Target == SkillTargetMode.Self || cast.Spec.Target == SkillTargetMode.AllUnits) primary = source;
            var teamEnemy = cast.SourceEnemy;
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Skill, cast.SourceId,
                primary?.Id ?? cast.TargetId, cast.Spec.Delivery, cast.DamageType));

            if (ExecuteBespokeSkill(cast, source, primary, power))
            {
                CompleteSkillCast(cast, source, repeated);
                return;
            }

            // A confirmed cast may lose its selected target before impact. Bespoke snapshot/reacquire
            // skills handle that above; ordinary targeted skills fizzle, but still count as a cast.
            if (primary == null && cast.Spec.Target != SkillTargetMode.Self && cast.Spec.Target != SkillTargetMode.AllUnits)
            {
                CompleteSkillCast(cast, source, repeated);
                return;
            }

            if (cast.Spec.Delivery == SkillDelivery.Charge && source != null && source.Alive && primary != null)
                ForceCharge(source, primary);

            var enemyTargets = SkillEnemyTargets(cast, primary).ToList();
            var allyTargets = SkillAllyTargets(cast, source, primary).ToList();
            var skillDamage = cast.Spec.Damage(cast.SourceStar, cast.SourceAttack, cast.SourceMagicAttack) * power;

            if (skillDamage > 0f)
            {
                if (cast.Spec.Target == SkillTargetMode.Self || cast.Spec.Target == SkillTargetMode.LowestAlly || cast.Spec.Target == SkillTargetMode.DenseAllies)
                {
                    foreach (var target in enemyTargets) ApplyRawDamage(source, target, skillDamage,
                        cast.DamageType, true, DamageSourceKind.Skill);
                }
                else if (primary != null && primary.Enemy != teamEnemy)
                {
                    ApplyRawDamage(source, primary, skillDamage, cast.DamageType, true, DamageSourceKind.Skill);
                }
            }

            if (cast.Spec.Secondary > 0f)
                foreach (var target in enemyTargets.Where(target => primary == null || target.Id != primary.Id))
                    ApplyRawDamage(source, target, skillDamage * cast.Spec.Secondary, cast.DamageType, true, DamageSourceKind.Skill);

            if (cast.Spec.Effect.HasValue)
            {
                var recipients = cast.Spec.Effect == CombatEffectType.DamageReduction || cast.Spec.Effect == CombatEffectType.AttackUp
                    ? allyTargets : enemyTargets;
                foreach (var target in recipients)
                    AddSkillStatus(source, target, cast.Spec.Effect.Value, cast.Spec.EffectValue * power,
                        cast.Spec.ResolveEffectDuration(cast.SourceStar), cast.SourceId);
            }

            if (source != null && source.Alive)
            {
                var authoredShield = cast.Spec.Shielding(cast.SourceStar, cast.SourceMagicAttack, source.MaxHealth) * power;
                if (authoredShield > 0f)
                {
                    source.AddOrReplaceSkillShield($"{cast.SourceId}:{cast.Spec.UnitId}", authoredShield,
                        Mathf.Max(.1f, cast.Spec.ResolveEffectDuration(cast.SourceStar)));
                    VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Shield, cast.SourceId, source.Id,
                        SkillDelivery.Area, cast.DamageType));
                }
                if (cast.Spec.SelfShield > 0f) source.Shield += source.MaxHealth * cast.Spec.SelfShield * power;
                if (cast.Spec.SelfAttackBuff > 0f)
                    source.AddEffect(CombatEffectType.AttackUp, cast.Spec.SelfAttackBuff * power, cast.Spec.EffectDuration, source.Id);
            }

            foreach (var ally in allyTargets)
            {
                if (cast.Spec.AllyShield > 0f) ally.Shield += ally.MaxHealth * cast.Spec.AllyShield * power;
                var authoredHealing = cast.Spec.Healing(cast.SourceStar, cast.SourceAttack, cast.SourceMagicAttack) * power;
                if (authoredHealing > 0f && (cast.Spec.Target == SkillTargetMode.LowestAlly ||
                    cast.Spec.Target == SkillTargetMode.DenseAllies || cast.Spec.Target == SkillTargetMode.AllUnits))
                {
                    Heal(ally, authoredHealing);
                    VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Heal, cast.SourceId, ally.Id,
                        SkillDelivery.Area, DamageType.Magic));
                }
                if (cast.Spec.HealPercent > 0f) Heal(ally, (ally.MaxHealth * cast.Spec.HealPercent + cast.Spec.HealFlat) * power);
                if (cast.Spec.AllyAttackBuff > 0f)
                    ally.AddEffect(CombatEffectType.AttackUp, cast.Spec.AllyAttackBuff * power, cast.Spec.EffectDuration, cast.SourceId);
            }

            if (source != null && source.Alive && cast.Spec.Target != SkillTargetMode.LowestAlly &&
                cast.Spec.Target != SkillTargetMode.DenseAllies && cast.Spec.Target != SkillTargetMode.AllUnits)
            {
                var authoredHealing = cast.Spec.Healing(cast.SourceStar, cast.SourceAttack, cast.SourceMagicAttack) * power;
                if (authoredHealing > 0f)
                {
                    Heal(source, authoredHealing);
                    VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Heal, cast.SourceId, source.Id,
                        SkillDelivery.Area, DamageType.Magic));
                }
            }

            CompleteSkillCast(cast, source, repeated);
        }

        private void CompleteSkillCast(PendingCast cast, Combatant source, bool repeated)
        {
            if (repeated) return;
            if (source != null && source.Alive)
            {
                var surgeCount = source.EquipmentCount(EquipmentEffectKind.AttackSpeedAfterCast);
                if (surgeCount > 0) source.AddNonStackingEffect(CombatEffectType.AttackSpeedUp,
                    .20f * surgeCount, 3f, source.Id);
                var reliquaryCount = source.EquipmentCount(EquipmentEffectKind.SpellPowerOnCastManaRefund);
                if (reliquaryCount > 0)
                {
                    source.BonusMagicAttack += 10f * reliquaryCount;
                    GainMana(source, 10f * reliquaryCount);
                }
                var wardCount = source.EquipmentCount(EquipmentEffectKind.TimedShieldOnCast);
                if (wardCount > 0) source.AddTimedShield(source.MaxHealth * .10f * wardCount, 2f);
                OnTalismanSkillCast(cast, source);
            }
            if (HasTalisman("mages_ink") && !firstSkillRepeated && !cast.SourceEnemy)
            {
                firstSkillRepeated = true;
                ExecuteSkill(cast, source, .40f, true);
            }
        }

        private void AddSkillStatus(Combatant source, Combatant target, CombatEffectType type, float value,
            float duration, int sourceId)
        {
            if (source != null && !source.Enemy && !firstStatusExtended && HasTalisman("loose_shackle") &&
                type != CombatEffectType.DamageReduction && type != CombatEffectType.AttackUp)
            { duration += 1.5f; firstStatusExtended = true; }
            if (target != null && !target.Enemy && HasTalisman("chime_of_cleansing") &&
                (type == CombatEffectType.Stun || type == CombatEffectType.Silence || type == CombatEffectType.Root) &&
                cleansingUsed.Add(target.Id)) duration *= .5f;
            if (source != null && !source.Enemy && source.Definition.Jobs.Contains("Battle Mage") &&
                type == CombatEffectType.Stun && HasTalisman("battlemage_lightning_ring")) duration += .25f;
            target?.AddEffect(type, value, duration, sourceId);
            if (target != null)
                VisualEvent?.Invoke(new CombatVisualEvent(IsControlEffect(type) ? CombatVisualEventKind.Control :
                    CombatVisualEventKind.Status, source?.Id ?? sourceId, target.Id, SkillDelivery.Area,
                    DamageType.Magic, type));
        }

        private static bool IsControlEffect(CombatEffectType type) =>
            type == CombatEffectType.Stun || type == CombatEffectType.Airborne || type == CombatEffectType.Root ||
            type == CombatEffectType.Silence || type == CombatEffectType.Taunt || type == CombatEffectType.Disarm ||
            type == CombatEffectType.Blind || type == CombatEffectType.Freeze || type == CombatEffectType.Slow;

        private void OnTalismanSkillCast(PendingCast cast, Combatant source)
        {
            if (HasTalisman("ancient_gearplate") && source.Definition.Lineages.Contains("Ancient") && ancientRefunded.Add(source.Id))
                GainMana(source, 15f);
            var ancientTier = playerSynergies.Tier("Ancient");
            if (ancientTier > 0 && source.Definition.Lineages.Contains("Ancient"))
                source.AddEffect(CombatEffectType.AttackSpeedUp, ancientTier == 1 ? .20f : .35f, 2f, source.Id);
            var elementalistTier = playerSynergies.Tier("Elementalist");
            if (elementalistTier > 0 && source.Definition.Jobs.Contains("Elementalist"))
            {
                var shield = source.MaxHealth * new[] { .04f, .06f, .08f }[elementalistTier - 1];
                source.AddTimedShield(shield, 4f);
                if (HasTalisman("elemental_prism") && elementalistFirstCast.Add(source.Id))
                {
                    var ally = units.Where(unit => unit.Alive && !unit.Enemy && unit.Id != source.Id)
                        .OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault();
                    ally?.AddTimedShield(shield * .5f, 4f);
                }
            }
            var shamanTier = playerSynergies.Tier("Shaman");
            if (shamanTier > 0 && source.Definition.Jobs.Contains("Shaman"))
            {
                var cap = new[] { 3, 5, 8 }[shamanTier - 1] +
                          (HasTalisman("shamans_tuning_fork") ? 2 : 0);
                if (shamanStacks < cap)
                {
                    shamanStacks++;
                    var ratio = new[] { .01f, .02f, .03f }[shamanTier - 1];
                    foreach (var ally in units.Where(unit => unit.Alive && !unit.Enemy)) ally.BonusMagicAttack += ally.MagicAttack * ratio;
                }
            }
        }

        private IEnumerable<Combatant> SkillEnemyTargets(PendingCast cast, Combatant primary)
        {
            var enemies = units.Where(unit => unit.Alive && unit.Enemy != cast.SourceEnemy);
            if (primary == null) return enemies.Take(0);
            if (cast.Spec.Target == SkillTargetMode.AllUnits) return enemies.OrderBy(unit => unit.Id);
            if (cast.Spec.Delivery == SkillDelivery.Line)
                return enemies.Where(unit => DistanceToSegment(unit.Row, unit.Column, cast.SourceRow, cast.SourceColumn, primary.Row, primary.Column) < .55f);
            if (cast.Spec.Delivery == SkillDelivery.Area || cast.Spec.Target == SkillTargetMode.DenseEnemies ||
                cast.Spec.Target == SkillTargetMode.Frontline || cast.Spec.Target == SkillTargetMode.NearbyEnemies ||
                cast.Spec.Target == SkillTargetMode.HighestAttack || cast.Spec.Target == SkillTargetMode.StrongestAllyTarget)
                return enemies.Where(unit => Chebyshev(unit.Row, unit.Column, primary.Row, primary.Column) <= 1)
                    .OrderBy(unit => unit.Id).Take(4);
            return new[] { primary };
        }

        private IEnumerable<Combatant> SkillAllyTargets(PendingCast cast, Combatant source, Combatant primary)
        {
            var center = primary != null && primary.Enemy == cast.SourceEnemy ? primary : source;
            if (center == null) return Array.Empty<Combatant>();
            if (cast.Spec.Target == SkillTargetMode.AllUnits)
                return units.Where(unit => unit.Alive && unit.Enemy == cast.SourceEnemy).OrderBy(unit => unit.Id);
            return units.Where(unit => unit.Alive && unit.Enemy == cast.SourceEnemy &&
                                      Chebyshev(unit.Row, unit.Column, center.Row, center.Column) <= 1)
                .OrderBy(unit => unit.Id);
        }

        private Combatant SelectSkillTarget(Combatant source, SkillTargetMode mode)
        {
            var enemies = units.Where(unit => IsTargetableEnemy(source, unit)).ToList();
            var allies = units.Where(unit => unit.Alive && unit.Enemy == source.Enemy).ToList();
            if (mode == SkillTargetMode.AllUnits) return source;
            if (mode == SkillTargetMode.Self) return source;
            if (mode == SkillTargetMode.LowestAlly) return allies.OrderBy(unit => unit.Health / unit.MaxHealth).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.DenseAllies) return allies.OrderByDescending(unit => NearbyCount(unit, allies, 2)).ThenBy(unit => CellKey(unit.Row, unit.Column)).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.Farthest) return enemies.OrderByDescending(unit => Chebyshev(source.Row, source.Column, unit.Row, unit.Column)).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.LowestHealth) return enemies.OrderBy(unit => unit.Health).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.DenseEnemies) return enemies.OrderByDescending(unit => NearbyCount(unit, enemies, 2))
                .ThenBy(unit => unit.Id == source.CurrentTargetId ? 0 : 1)
                .ThenBy(unit => CellKey(unit.Row, unit.Column)).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.Frontline) return enemies.OrderBy(unit => source.Enemy ? 7 - unit.Row : unit.Row).ThenBy(unit => unit.Column).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.HighestAttack) return enemies.OrderByDescending(unit => unit.EffectiveAttack).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.NearbyEnemies) return enemies.OrderBy(unit => Chebyshev(source.Row, source.Column, unit.Row, unit.Column)).ThenBy(unit => unit.Id).FirstOrDefault();
            if (mode == SkillTargetMode.StrongestAllyTarget)
            {
                var ally = allies.OrderByDescending(unit => unit.EffectiveAttack).ThenBy(unit => unit.Id).FirstOrDefault();
                return ally == null ? null : AcquireOrKeepTarget(ally);
            }
            return AcquireOrKeepTarget(source);
        }

        private void ResolveReservedMovement(IEnumerable<(Combatant unit, Combatant target)> movers)
        {
            var pending = movers.Where(item => item.unit.Alive && item.target.Alive && !item.unit.ActionLocked)
                .OrderBy(item => item.unit.Id).ToList();
            var movingUnitIds = new HashSet<int>(pending.Select(item => item.unit.Id));
            var reserved = new HashSet<int>();
            var reservations = new Dictionary<int, MovementReservation>();

            while (pending.Count > 0)
            {
                var proposals = pending.Select(item =>
                    (item, next: FindNextStep(item.unit, item.target, reserved, movingUnitIds)))
                    .Where(value => value.next.HasValue).ToList();
                if (proposals.Count == 0) break;

                var winners = proposals.GroupBy(value => CellKey(value.next.Value.row, value.next.Value.column))
                    .Select(group => group.OrderBy(value => value.item.unit.Id).First()).ToList();
                var winnerIds = new HashSet<int>(winners.Select(value => value.item.unit.Id));
                foreach (var winner in winners)
                {
                    var next = winner.next.Value;
                    reservations[winner.item.unit.Id] = new MovementReservation(winner.item.unit, next.row, next.column);
                    reserved.Add(CellKey(next.row, next.column));
                }

                var proposedIds = new HashSet<int>(proposals.Select(value => value.item.unit.Id));
                pending = pending.Where(item => proposedIds.Contains(item.unit.Id) && !winnerIds.Contains(item.unit.Id))
                    .OrderBy(item => item.unit.Id).ToList();
            }

            RemoveInvalidMovementDependencies(reservations);
            foreach (var reservation in reservations.Values.OrderBy(value => value.Unit.Id))
            {
                reservation.Unit.Row = reservation.Row;
                reservation.Unit.Column = reservation.Column;
                reservation.Unit.MoveCooldown = reservation.Cost;
            }
        }

        private (int row, int column)? FindNextStep(Combatant source, Combatant target, HashSet<int> reserved,
            HashSet<int> movingUnitIds)
        {
            var paths = new List<PathResult>();
            for (var row = 0; row < 8; row++)
            for (var column = 0; column < 8; column++)
            {
                if (Chebyshev(row, column, target.Row, target.Column) > source.EffectiveAttackRange) continue;
                if (reserved.Contains(CellKey(row, column))) continue;
                var occupant = UnitAt(row, column, source.Id);
                if (occupant != null && (occupant.Enemy != source.Enemy || !movingUnitIds.Contains(occupant.Id))) continue;
                var path = FindPath(source.Row, source.Column, row, column, source.Id, reserved);
                if (path != null) paths.Add(path);
            }
            if (paths.Count == 0) return null;
            return paths.OrderBy(path => path.Cost).ThenBy(path => path.Diagonals)
                .ThenBy(path => Chebyshev(source.Row, source.Column, path.EndRow, path.EndColumn))
                .ThenByDescending(path => path.EndRow).ThenBy(path => path.EndColumn)
                .Select(path => path.FirstStep).FirstOrDefault();
        }

        private void RemoveInvalidMovementDependencies(Dictionary<int, MovementReservation> reservations)
        {
            RemoveReservationsWithoutVacatingOccupants(reservations);
            var cycleIds = new HashSet<int>();
            foreach (var startId in reservations.Keys.ToList())
            {
                var path = new List<int>();
                var pathIndex = new Dictionary<int, int>();
                var currentId = startId;
                while (reservations.TryGetValue(currentId, out var current))
                {
                    if (pathIndex.TryGetValue(currentId, out var cycleStart))
                    {
                        for (var index = cycleStart; index < path.Count; index++) cycleIds.Add(path[index]);
                        break;
                    }
                    pathIndex[currentId] = path.Count;
                    path.Add(currentId);
                    var occupant = UnitAt(current.Row, current.Column, current.Unit.Id);
                    if (occupant == null) break;
                    currentId = occupant.Id;
                }
            }

            foreach (var cycleId in cycleIds) reservations.Remove(cycleId);
            RemoveReservationsWithoutVacatingOccupants(reservations);
        }

        private void RemoveReservationsWithoutVacatingOccupants(Dictionary<int, MovementReservation> reservations)
        {
            bool removed;
            do
            {
                removed = false;
                foreach (var reservation in reservations.Values.ToList())
                {
                    var occupant = UnitAt(reservation.Row, reservation.Column, reservation.Unit.Id);
                    if (occupant == null || reservations.ContainsKey(occupant.Id)) continue;
                    reservations.Remove(reservation.Unit.Id);
                    removed = true;
                }
            } while (removed);
        }

        private PathResult FindPath(int startRow, int startColumn, int endRow, int endColumn, int moverId, HashSet<int> reserved)
        {
            if (startRow == endRow && startColumn == endColumn)
                return new PathResult(0f, 0, endRow, endColumn, (startRow, startColumn));
            var open = new List<PathNode> { new PathNode(startRow, startColumn, 0f, 0, -1) };
            var best = new Dictionary<int, (float cost, int diagonals)> { [CellKey(startRow, startColumn)] = (0f, 0) };
            while (open.Count > 0)
            {
                var node = open.OrderBy(value => value.Cost + Heuristic(value.Row, value.Column, endRow, endColumn))
                    .ThenBy(value => value.Diagonals).ThenBy(value => value.Order).First();
                open.Remove(node);
                if (node.Row == endRow && node.Column == endColumn)
                {
                    var first = node;
                    while (first.Parent != null && first.Parent.Parent != null) first = first.Parent;
                    return new PathResult(node.Cost, node.Diagonals, endRow, endColumn, (first.Row, first.Column));
                }
                for (var index = 0; index < Directions.Length; index++)
                {
                    var direction = Directions[index];
                    var row = node.Row + direction.row;
                    var column = node.Column + direction.column;
                    if (!Inside(row, column) || BlockedForPath(row, column, moverId, endRow, endColumn, reserved)) continue;
                    var diagonal = direction.row != 0 && direction.column != 0;
                    if (diagonal && (BlockedForPath(node.Row + direction.row, node.Column, moverId, endRow, endColumn, reserved) ||
                                     BlockedForPath(node.Row, node.Column + direction.column, moverId, endRow, endColumn, reserved))) continue;
                    var cost = node.Cost + (diagonal ? 1.5f : 1f);
                    var diagonals = node.Diagonals + (diagonal ? 1 : 0);
                    var key = CellKey(row, column);
                    if (best.TryGetValue(key, out var known) && (known.cost < cost - .001f ||
                        (Mathf.Abs(known.cost - cost) < .001f && known.diagonals <= diagonals))) continue;
                    best[key] = (cost, diagonals);
                    open.Add(new PathNode(row, column, cost, diagonals, index, node));
                }
            }
            return null;
        }

        private Combatant AcquireOrKeepTarget(Combatant source)
        {
            var taunterId = source.EffectSources(CombatEffectType.Taunt).FirstOrDefault();
            if (taunterId != 0)
            {
                var taunter = units.FirstOrDefault(unit => unit.Id == taunterId);
                if (taunter != null && IsTargetableEnemy(source, taunter))
                {
                    source.CurrentTargetId = taunter.Id;
                    return taunter;
                }
            }
            var commandedMark = units.Where(unit => IsTargetableEnemy(source, unit) && unit.HasEffect(CombatEffectType.CommandMark) &&
                    Chebyshev(source.Row, source.Column, unit.Row, unit.Column) <= source.EffectiveAttackRange)
                .OrderBy(unit => unit.Id).FirstOrDefault();
            if (commandedMark != null)
            {
                source.CurrentTargetId = commandedMark.Id;
                return commandedMark;
            }
            var current = units.FirstOrDefault(unit => unit.Id == source.CurrentTargetId);
            var enemyInAttackRange = units.Where(unit => IsTargetableEnemy(source, unit) &&
                    Chebyshev(source.Row, source.Column, unit.Row, unit.Column) <= source.EffectiveAttackRange)
                .OrderBy(unit => Chebyshev(source.Row, source.Column, unit.Row, unit.Column))
                .ThenBy(unit => unit.Health)
                .ThenBy(unit => RolePriority(unit.Definition.Role))
                .ThenBy(unit => unit.Id)
                .FirstOrDefault();
            if (enemyInAttackRange != null)
            {
                source.CurrentTargetId = enemyInAttackRange.Id;
                return enemyInAttackRange;
            }
            if (current != null && IsTargetableEnemy(source, current) &&
                Chebyshev(source.Row, source.Column, current.Row, current.Column) < source.EffectiveAttackRange + 2) return current;
            current = units.Where(unit => IsTargetableEnemy(source, unit))
                .OrderBy(unit => Chebyshev(source.Row, source.Column, unit.Row, unit.Column))
                .ThenBy(unit => unit.Health).ThenBy(unit => RolePriority(unit.Definition.Role)).ThenBy(unit => unit.Id)
                .FirstOrDefault();
            source.CurrentTargetId = current?.Id ?? -1;
            return current;
        }

        private bool IsTargetableEnemy(Combatant source, Combatant target) => target.Alive && target.Enemy != source.Enemy &&
            !target.HasEffect(CombatEffectType.Untargetable) && !target.HasEffect(CombatEffectType.Stealth);

        private void Attack(Combatant source, Combatant target)
        {
            source.AttackCooldown = 1f / Mathf.Max(.01f, source.EffectiveAttackSpeed);
            var ancientMana = !source.Enemy && source.Definition.Lineages.Contains("Ancient")
                ? playerSynergies.Tier("Ancient") == 1 ? 5f : playerSynergies.Tier("Ancient") >= 2 ? 8f : 0f : 0f;
            GainMana(source, 10f + ancientMana + 5f * source.EquipmentCount(EquipmentEffectKind.BasicAttackMana));
            var goblTier = !source.Enemy && source.Definition.Lineages.Contains("Gobl") ? playerSynergies.Tier("Gobl") : 0;
            if (goblTier > 0 && source.GoblAttackStacks < new[] { 4, 6, 8 }[goblTier - 1])
            {
                source.GoblAttackStacks++;
                source.PermanentCombatAttackSpeed += new[] { .02f, .03f, .04f }[goblTier - 1];
            }
            var repeaterCount = source.EquipmentCount(EquipmentEffectKind.InfiniteAttackSpeed);
            if (repeaterCount > 0) source.PermanentCombatAttackSpeed += .08f * repeaterCount;
            if (source.HasEffect(CombatEffectType.Stealth)) source.RemoveEffects(CombatEffectType.Stealth);
            if (source.HasEffect(CombatEffectType.Blind)) return;
            var critical = random.Value() < source.EffectiveCriticalChance;
            if (critical && !source.Enemy && HasTalisman("assassins_black_coin") &&
                source.Definition.Jobs.Contains("Assassin") && firstCritManaGranted.Add(source.Id)) GainMana(source, 8f);
            var amount = source.EffectiveAttack * (critical ? 1.5f : 1f);
            if (source.Definition.Distance == CombatDistance.Ranged)
            {
                VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.BasicProjectile, source.Id,
                    target.Id, SkillDelivery.Projectile, DamageType.Physical));
                pendingHits.Add(new PendingHit(source.Id, target.Id, amount, DamageType.Physical, .25f, true));
            }
            else
            {
                VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.BasicMelee, source.Id,
                    target.Id, SkillDelivery.Direct, DamageType.Physical));
                ApplyRawDamage(source, target, amount, DamageType.Physical, true, DamageSourceKind.Basic);
            }
            var warriorTier = !source.Enemy ? playerSynergies.Tier("Warrior") : 0;
            if (warriorTier > 0 && source.Definition.Jobs.Contains("Warrior") &&
                random.Value() < new[] { .12f, .22f, .35f }[warriorTier - 1])
            {
                warriorBonusAttacks[source.Id] = warriorBonusAttacks.TryGetValue(source.Id, out var count) ? count + 1 : 1;
                if (HasTalisman("warriors_second_grip") && warriorBonusAttacks[source.Id] % 3 == 0) GainMana(source, 10f);
                if (source.Definition.Distance == CombatDistance.Ranged)
                    pendingHits.Add(new PendingHit(source.Id, target.Id, amount, DamageType.Physical, .25f, true));
                else ApplyRawDamage(source, target, amount, DamageType.Physical, true, DamageSourceKind.Basic);
            }
        }

        private void ResolvePendingHits()
        {
            var ready = new List<PendingHit>();
            for (var i = pendingHits.Count - 1; i >= 0; i--)
            {
                var hit = pendingHits[i];
                hit.Delay -= TickDuration;
                if (hit.Delay > 0f) { pendingHits[i] = hit; continue; }
                pendingHits.RemoveAt(i); ready.Add(hit);
            }
            foreach (var hit in ready.OrderBy(value => units.FirstOrDefault(unit => unit.Id == value.SourceId)?.Enemy ?? true)
                         .ThenBy(value => value.SourceId))
            {
                var source = units.FirstOrDefault(unit => unit.Id == hit.SourceId);
                var target = units.FirstOrDefault(unit => unit.Id == hit.TargetId);
                if (source == null || target == null || !source.Alive || !target.Alive) continue;
                if (hit.CancelOutOfRange && Chebyshev(source.Row, source.Column, target.Row, target.Column) > source.EffectiveAttackRange) continue;
                ApplyRawDamage(source, target, hit.Amount, hit.Type, true, DamageSourceKind.Basic);
                if (!units.Any(unit => unit.Alive && unit.Enemy == target.Enemy))
                {
                    CheckElimination();
                    return;
                }
            }
        }

        private float ApplyRawDamage(Combatant source, Combatant target, float rawAmount, DamageType type, bool lifeSteal,
            DamageSourceKind sourceKind = DamageSourceKind.Effect, bool trueDamage = false, bool transferredDamage = false)
        {
            if (!target.Alive || target.HasEffect(CombatEffectType.Invulnerable)) return 0f;
            var protectEarlyPlayer = protectLastPlayerAtTenPercent && !target.Enemy && LivingCount(false) == 1;
            if (protectEarlyPlayer && target.Health <= target.MaxHealth * .10f) return 0f;
            var wasAlive = target.Alive;
            var defense = type == DamageType.Physical ? target.EffectivePhysicalDefense : target.EffectiveMagicDefense;
            var amount = trueDamage ? rawAmount : rawAmount * 100f / (100f + Mathf.Max(0f, defense));
            var assassinSkillCrit = source != null && !source.Enemy && source.Definition.Jobs.Contains("Assassin") &&
                                    playerSynergies.Tier("Assassin") > 0;
            var skillCanCrit = source != null && (source.AbilityCanCrit || assassinSkillCrit ||
                                                   (!source.Enemy && HasTalisman("black_flame_seal")));
            var skillCritChance = source == null ? 0f : source.AbilityCanCrit || assassinSkillCrit
                ? source.EffectiveCriticalChance : source.EffectiveCriticalChance * .60f;
            var skillCritical = sourceKind == DamageSourceKind.Skill && skillCanCrit && random.Value() < skillCritChance;
            if (skillCritical)
            {
                amount *= 1.5f;
                if (!source.Enemy && HasTalisman("assassins_black_coin") &&
                    source.Definition.Jobs.Contains("Assassin") && firstCritManaGranted.Add(source.Id)) GainMana(source, 8f);
            }
            if (sourceKind == DamageSourceKind.Basic)
                amount *= Mathf.Max(0f, 1f - .10f * target.EquipmentCount(EquipmentEffectKind.BasicDamageReductionShred));
            if (sourceKind == DamageSourceKind.Skill)
                amount *= Mathf.Max(0f, 1f - .05f * target.EquipmentCount(EquipmentEffectKind.SkillDamageReductionShred));
            if (source != null) amount *= 1f + source.DamageDealtBonus;
            if (source != null && !source.Enemy && source.Definition.Jobs.Contains("Hunter"))
            {
                var hunterTier = playerSynergies.Tier("Hunter");
                if (hunterTier > 0)
                {
                    var perTile = new[] { .03f, .05f, .08f }[hunterTier - 1];
                    var cap = new[] { .15f, .30f, .40f }[hunterTier - 1] +
                              (HasTalisman("hunters_windfeather") ? perTile : 0f);
                    amount *= 1f + Mathf.Min(cap, perTile * Chebyshev(source.Row, source.Column, target.Row, target.Column));
                }
            }
            if (source != null && !source.Enemy && sourceKind != DamageSourceKind.Effect && HasTalisman("cruel_needle") &&
                target.Effects.Any(effect => effect.Remaining > 0f)) amount *= 1.08f;
            if (source != null && source.Enemy && sourceKind == DamageSourceKind.Skill && !target.Enemy &&
                HasTalisman("spellward_talisman") && spellwardProtected.Add(target.Id))
            { amount *= .5f; source.AddEffect(CombatEffectType.Silence, 1f, 1f, target.Id); }
            amount *= 1f + target.EffectSum(CombatEffectType.Vulnerable) + target.EffectSum(CombatEffectType.Mark);
            amount *= Mathf.Max(0f, 1f - target.EffectSum(CombatEffectType.DamageReduction));
            if (!transferredDamage && target.DamageTransferRemaining > 0f && target.DamageTransferRatio > 0f)
            {
                var protector = units.FirstOrDefault(unit => unit.Id == target.ProtectorId && unit.Alive && unit.Enemy == target.Enemy);
                if (protector != null && protector.Id != target.Id)
                {
                    var transferred = amount * Mathf.Clamp01(target.DamageTransferRatio);
                    amount -= transferred;
                    ApplyTransferredDamage(protector, transferred, type);
                }
            }
            var absorbed = Mathf.Min(target.Shield, amount);
            target.ConsumeShield(absorbed);
            var healthDamage = Mathf.Max(0f, amount - absorbed);
            target.Health = protectEarlyPlayer
                ? Mathf.Max(target.MaxHealth * .10f, target.Health - healthDamage)
                : Mathf.Max(0f, target.Health - healthDamage);
            if (source != null && !source.Enemy && sourceKind == DamageSourceKind.Skill &&
                source.Definition.Jobs.Contains("Battle Mage") && target.Alive)
            {
                var tier = playerSynergies.Tier("Battle Mage");
                if (tier > 0) AddSkillStatus(source, target, CombatEffectType.Stun, 1f,
                    tier == 1 ? 1f : 1.5f, source.Id);
            }
            if (source != null && !source.Enemy && sourceKind == DamageSourceKind.Basic)
            {
                alliedBasicHitCount++;
                if (HasTalisman("tenth_beat") && alliedBasicHitCount % 10 == 0)
                    foreach (var ally in units.Where(unit => unit.Alive && !unit.Enemy)) GainMana(ally, 3f);
            }
            if (target.Definition.Role == CombatRole.Tank && target.TankManaCooldown <= 0f)
            {
                GainMana(target, 5f); target.TankManaCooldown = .5f;
            }
            if (source != null && lifeSteal && source.LifeSteal > 0f) Heal(source, healthDamage * source.LifeSteal, true);
            if (source != null && amount > 0f && source.Definition.Id == "char_004")
                RecordChar004Contribution(source, target);

            if (source != null && sourceKind != DamageSourceKind.Effect)
            {
                if (source.HasEquipment(EquipmentEffectKind.HealingReductionOnDamage))
                    target.AddEffect(CombatEffectType.HealingReduction, .5f, DefaultEquipmentDebuffDuration, source.Id);
                if (type == DamageType.Physical)
                {
                    var shred = source.EquipmentCount(EquipmentEffectKind.PhysicalShredOnDamage);
                    if (shred > 0) target.AddNonStackingEffect(CombatEffectType.ArmorBreak, .30f, 3f, EquipmentPhysicalBreakSource);
                }
                else
                {
                    var shred = source.EquipmentCount(EquipmentEffectKind.MagicShredOnDamage);
                    if (shred > 0) target.AddNonStackingEffect(CombatEffectType.MagicBreak, .50f, 3f, EquipmentMagicBreakSource);
                }
            }

            if (source != null && sourceKind == DamageSourceKind.Basic)
            {
                var thornsShred = target.EquipmentCount(EquipmentEffectKind.BasicDamageReductionShred);
                if (thornsShred > 0) source.AddNonStackingEffect(CombatEffectType.ArmorBreak, .40f, 3f, EquipmentPhysicalBreakSource);
                var defenseItems = target.EquipmentCount(EquipmentEffectKind.DefenseOnBasicHit);
                if (defenseItems > 0)
                    target.DefenseHitStacks = Mathf.Min(25 * defenseItems, target.DefenseHitStacks + defenseItems);
                if (target.EquipmentTriggerCooldown <= 0f)
                {
                    var reflected = 50f * target.EquipmentCount(EquipmentEffectKind.BasicReflectTrue) +
                                    100f * target.EquipmentCount(EquipmentEffectKind.LegendaryBasicReflectShred);
                    if (reflected > 0f)
                    {
                        target.EquipmentTriggerCooldown = .5f;
                        ApplyRawDamage(target, source, reflected, DamageType.Physical, false, DamageSourceKind.Effect, true);
                    }
                    var legendaryReflect = target.EquipmentCount(EquipmentEffectKind.LegendaryBasicReflectShred);
                    if (legendaryReflect > 0)
                        source.AddNonStackingEffect(CombatEffectType.ArmorBreak, .50f, 3f, EquipmentPhysicalBreakSource);
                }
            }
            else if (source != null && sourceKind == DamageSourceKind.Skill)
            {
                var counter = target.EquipmentCount(EquipmentEffectKind.SkillDamageReductionShred);
                if (counter > 0) source.AddNonStackingEffect(CombatEffectType.MagicBreak, .40f, 3f, EquipmentMagicBreakSource);
                var pulse = target.EquipmentCount(EquipmentEffectKind.MagicDefensePulseOnSkillHit);
                if (pulse > 0)
                    foreach (var enemy in units.Where(unit => unit.Alive && unit.Enemy != target.Enemy &&
                                 Chebyshev(unit.Row, unit.Column, target.Row, target.Column) <= 2))
                        enemy.AddNonStackingEffect(CombatEffectType.MagicBreak, .20f, DefaultEquipmentDebuffDuration,
                            EquipmentMagicBreakSource);
            }

            if (target.Alive && target.Health <= target.MaxHealth * .5f && !target.EmergencyTriggered &&
                target.HasEquipment(EquipmentEffectKind.EmergencyShieldStealth))
            {
                target.EmergencyTriggered = true;
                target.Shield += target.MaxHealth * .25f * target.EquipmentCount(EquipmentEffectKind.EmergencyShieldStealth);
                target.AddEffect(CombatEffectType.Stealth, 1f, 3f, target.Id);
            }
            if (!protectEarlyPlayer && source != null && target.Alive && source.HasEquipment(EquipmentEffectKind.Execute) &&
                target.Health <= target.MaxHealth * .10f) target.Health = 0f;
            if (wasAlive && !target.Alive)
            {
                TriggerBespokeDeathEffects(target);
                if (target.Id == bountyTargetId) BountyKilled = true;
                OnUnitKilled(source, target);
            }
            return amount;
        }

        private void ApplyTransferredDamage(Combatant protector, float amount, DamageType type)
        {
            if (protector == null || !protector.Alive || protector.HasEffect(CombatEffectType.Invulnerable)) return;
            var resolved = amount * Mathf.Max(0f, 1f - protector.EffectSum(CombatEffectType.DamageReduction));
            var absorbed = Mathf.Min(protector.Shield, resolved);
            protector.ConsumeShield(absorbed);
            protector.Health = Mathf.Max(0f, protector.Health - Mathf.Max(0f, resolved - absorbed));
            VisualEvent?.Invoke(new CombatVisualEvent(CombatVisualEventKind.Skill, protector.Id, protector.Id,
                SkillDelivery.Direct, type));
            if (!protector.Alive) OnUnitKilled(null, protector);
        }

        private void OnUnitKilled(Combatant source, Combatant target)
        {
            AwardChar004Contributors(target);
            // Death during windup cancels the not-yet-confirmed cast. Once ResolvePendingCasts
            // removes it from the queue, any bespoke scheduled impacts remain authoritative.
            if (target.Casting) CancelWindup(target);
            if (!target.Enemy)
            {
                var survivors = units.Where(unit => unit.Alive && !unit.Enemy).ToList();
                if (!firstAllyDeathHandled)
                {
                    firstAllyDeathHandled = true;
                    if (HasTalisman("first_funeral_bell"))
                        foreach (var ally in survivors) ally.Shield += ally.MaxHealth * .08f;
                }
                if (HasTalisman("feather_of_vengeance"))
                {
                    var nearest = survivors.OrderBy(unit => Chebyshev(unit.Row, unit.Column, target.Row, target.Column))
                        .ThenBy(unit => unit.Id).FirstOrDefault();
                    nearest?.AddEffect(CombatEffectType.AttackUp, .20f, 6f, target.Id);
                    nearest?.AddEffect(CombatEffectType.MagicAttackUp, .20f, 6f, target.Id);
                }
                var demonTier = playerSynergies.Tier("Demon");
                if (demonTier > 0)
                {
                    var cap = new[] { 5, 6, 8 }[demonTier - 1] + (HasTalisman("demonic_ashtray") ? 2 : 0);
                    var ratio = new[] { .02f, .03f, .05f }[demonTier - 1];
                    foreach (var demon in survivors.Where(unit => unit.Definition.Lineages.Contains("Demon") && unit.DemonDeathStacks < cap))
                    { demon.DemonDeathStacks++; demon.BonusAttack += demon.Attack * ratio; }
                }
                var necroTier = playerSynergies.Tier("Necromancer");
                var reviveCap = necroTier == 1 ? 1 : necroTier >= 2 ? 2 : 0;
                if (necroTier > 0 && necromancerRevives < reviveCap && revivedUnits.Add(target.Id))
                {
                    necromancerRevives++;
                    target.Health = target.MaxHealth * (necroTier == 1 ? .50f : .40f);
                    if (HasTalisman("gravekeepers_nail"))
                    {
                        target.AddEffect(CombatEffectType.AttackUp, .20f, 5f, target.Id);
                        target.AddEffect(CombatEffectType.MagicAttackUp, .20f, 5f, target.Id);
                    }
                }
            }
            else
            {
                if (!firstEnemyDeathHandled)
                {
                    firstEnemyDeathHandled = true;
                    if (HasTalisman("first_victory_bell"))
                        foreach (var ally in units.Where(unit => unit.Alive && !unit.Enemy)) GainMana(ally, 10f);
                }
                if (source != null && !source.Enemy)
                {
                    if (HasTalisman("execution_drum") && killManaGranted.Add(source.Id)) GainMana(source, 20f);
                    var goblTier = playerSynergies.Tier("Gobl");
                    if (goblTier > 0 && source.Definition.Lineages.Contains("Gobl"))
                    {
                        var value = new[] { .20f, .35f, .50f }[goblTier - 1];
                        var duration = 2f + (HasTalisman("gobl_stopwatch") ? 2f : 0f);
                        source.AddEffect(CombatEffectType.AttackUp, value, duration, source.Id);
                        source.AddEffect(CombatEffectType.MoveSpeedUp, value, duration, source.Id);
                    }
                    OnEquipmentKill(source);
                }
            }
        }

        private static void OnEquipmentKill(Combatant source)
        {
            var attackPerKill = source.EquipmentCount(EquipmentEffectKind.AttackPerKill);
            if (attackPerKill > 0) source.BonusAttack += 10f * attackPerKill;
            foreach (var item in source.Equipment.Where(item => item.Definition.EquipmentEffect == EquipmentEffectKind.PermanentAttackOnKill))
            {
                item.PersistentAttack++;
                source.BonusAttack += 1f;
            }
            foreach (var item in source.Equipment.Where(item => item.Definition.EquipmentEffect == EquipmentEffectKind.PermanentMagicOnKill))
            {
                item.PersistentMagicAttack++;
                source.BonusMagicAttack += 1f;
            }
            var frenzy = source.EquipmentCount(EquipmentEffectKind.KillFrenzy);
            if (frenzy > 0)
            {
                source.AddEffect(CombatEffectType.FlatAttackUp, 10f * frenzy, 5f, source.Id);
                source.AddEffect(CombatEffectType.AttackSpeedUp, .25f * frenzy, 5f, source.Id);
                source.AddEffect(CombatEffectType.MoveSpeedUp, .50f * frenzy, 5f, source.Id);
            }
            var range = source.EquipmentCount(EquipmentEffectKind.RangeOnKill);
            if (range > 0) source.BonusRange += range;
        }

        private void Heal(Combatant target, float amount, bool lifeSteal = false)
        {
            if (!target.Alive) return;
            var multiplier = Mathf.Max(0f, 1f - Mathf.Max(target.EffectSum(CombatEffectType.Wound),
                target.EffectSum(CombatEffectType.HealingReduction)));
            var effective = amount * multiplier;
            var missing = target.MaxHealth - target.Health;
            target.Health = Mathf.Min(target.MaxHealth, target.Health + effective);
            var overflow = Mathf.Max(0f, effective - missing);
            if (overflow <= 0f || target.Enemy) return;
            var shield = HasTalisman("healers_thread") ? overflow * .50f : 0f;
            var cap = target.MaxHealth * .12f;
            if (lifeSteal && HasTalisman("undead_shroud") && target.Definition.Lineages.Contains("Undead"))
            { shield = Mathf.Max(shield, overflow); cap = Mathf.Max(cap, target.MaxHealth * .10f); }
            var granted = Mathf.Min(shield, Mathf.Max(0f, cap - target.TalismanOverhealShield));
            target.TalismanOverhealShield += granted;
            target.Shield += granted;
        }

        private void GainMana(Combatant target, float amount)
        {
            if (target.HasEffect(CombatEffectType.ManaBurn)) amount *= .5f;
            if (target.Casting) target.StoredMana += amount;
            else
            {
                var cap = !target.Enemy && HasTalisman("surplus_mana_battery") ? target.MaxMana + 50f : target.MaxMana;
                target.Mana = Mathf.Min(cap, target.Mana + amount);
            }
        }

        private void ForceCharge(Combatant source, Combatant target)
        {
            if (source == null || target == null) return;
            var rowDirection = Math.Sign(target.Row - source.Row);
            var columnDirection = Math.Sign(target.Column - source.Column);
            if (rowDirection == 0 && columnDirection == 0) return;
            var destinationRow = source.Row;
            var destinationColumn = source.Column;
            for (var step = 1; step <= 3; step++)
            {
                var row = source.Row + rowDirection * step;
                var column = source.Column + columnDirection * step;
                if (!Inside(row, column) || UnitAt(row, column) != null) break;
                destinationRow = row;
                destinationColumn = column;
            }
            source.Row = destinationRow;
            source.Column = destinationColumn;
        }

        private void UpdateStalemate()
        {
            var playerDurability = TeamDurability(false);
            var enemyDurability = TeamDurability(true);
            var playerLiving = LivingCount(false);
            var enemyLiving = LivingCount(true);
            var progressed = playerDurability < lowestPlayerDurability - .01f || enemyDurability < lowestEnemyDurability - .01f ||
                             playerLiving != lastPlayerLiving || enemyLiving != lastEnemyLiving;
            if (playerDurability < lowestPlayerDurability) lowestPlayerDurability = playerDurability;
            if (enemyDurability < lowestEnemyDurability) lowestEnemyDurability = enemyDurability;
            lastPlayerLiving = playerLiving; lastEnemyLiving = enemyLiving;
            noProgressTime = progressed ? 0f : noProgressTime + TickDuration;
            if (noProgressTime < StalemateSeconds) return;
            IsComplete = true; Stalemate = true;
            PlayerWon = protectLastPlayerAtTenPercent && playerLiving > 0;
            pendingHits.Clear(); pendingCasts.Clear();
        }

        private bool CheckElimination()
        {
            var playersAlive = units.Any(unit => unit.Alive && !unit.Enemy);
            var enemiesAlive = units.Any(unit => unit.Alive && unit.Enemy);
            if (playersAlive && enemiesAlive) return false;
            IsComplete = true; PlayerWon = playersAlive && !enemiesAlive; pendingHits.Clear(); pendingCasts.Clear();
            return true;
        }

        private int LivingCount(bool enemy) => units.Count(unit => unit.Alive && unit.Enemy == enemy);
        private float TeamDurability(bool enemy) => units.Where(unit => unit.Alive && unit.Enemy == enemy).Sum(unit => unit.Health + unit.Shield);
        private bool Occupied(int row, int column) => units.Any(unit => unit.Alive && unit.Row == row && unit.Column == column);
        private Combatant UnitAt(int row, int column, int excludedId = -1) =>
            units.FirstOrDefault(unit => unit.Alive && unit.Id != excludedId && unit.Row == row && unit.Column == column);
        private bool BlockedForPath(int row, int column, int moverId, int endRow, int endColumn, HashSet<int> reserved)
        {
            if (!Inside(row, column)) return true;
            if (reserved.Contains(CellKey(row, column))) return true;
            if (row == endRow && column == endColumn) return false;
            return units.Any(unit => unit.Alive && unit.Id != moverId && unit.Row == row && unit.Column == column);
        }
        private static int NearbyCount(Combatant center, IEnumerable<Combatant> values, int range = 1) => values.Count(unit => Chebyshev(center.Row, center.Column, unit.Row, unit.Column) <= range);
        private static int CellKey(int row, int column) => row * 8 + column;
        private static bool Inside(int row, int column) => row >= 0 && row < 8 && column >= 0 && column < 8;
        private static int Chebyshev(int rowA, int columnA, int rowB, int columnB) => Mathf.Max(Mathf.Abs(rowA - rowB), Mathf.Abs(columnA - columnB));
        private static float Heuristic(int rowA, int columnA, int rowB, int columnB)
        {
            var diagonal = Mathf.Min(Mathf.Abs(rowA - rowB), Mathf.Abs(columnA - columnB));
            var straight = Mathf.Max(Mathf.Abs(rowA - rowB), Mathf.Abs(columnA - columnB)) - diagonal;
            return diagonal * 1.5f + straight;
        }
        private static float DistanceToSegment(float row, float column, float startRow, float startColumn, float endRow, float endColumn)
        {
            var x = endRow - startRow; var y = endColumn - startColumn;
            var length = x * x + y * y;
            if (length <= .0001f) return Mathf.Sqrt((row - startRow) * (row - startRow) + (column - startColumn) * (column - startColumn));
            var t = Mathf.Clamp01(((row - startRow) * x + (column - startColumn) * y) / length);
            var dr = row - (startRow + t * x); var dc = column - (startColumn + t * y);
            return Mathf.Sqrt(dr * dr + dc * dc);
        }
        private static int RolePriority(CombatRole role) => role switch
        { CombatRole.Assassin => 0, CombatRole.Mage => 1, CombatRole.Support => 2, CombatRole.Warrior => 3, CombatRole.RangedDealer => 3, _ => 4 };

        private sealed class PathNode
        {
            public PathNode(int row, int column, float cost, int diagonals, int order, PathNode parent = null)
            { Row=row; Column=column; Cost=cost; Diagonals=diagonals; Order=order; Parent=parent; }
            public int Row, Column, Diagonals, Order; public float Cost; public PathNode Parent;
        }
        private sealed class PathResult
        {
            public PathResult(float cost, int diagonals, int endRow, int endColumn, (int row,int column) first)
            { Cost=cost; Diagonals=diagonals; EndRow=endRow; EndColumn=endColumn; FirstStep=first; }
            public float Cost; public int Diagonals, EndRow, EndColumn; public (int row,int column) FirstStep;
        }
        private sealed class MovementReservation
        {
            public MovementReservation(Combatant unit, int row, int column)
            {
                Unit = unit; Row = row; Column = column;
                var baseCooldown = unit.Row != row && unit.Column != column ? 1.5f : 1f;
                Cost = baseCooldown * unit.MovementCooldownMultiplier;
            }
            public Combatant Unit; public int Row, Column; public float Cost;
        }
        private struct PendingHit
        {
            public PendingHit(int sourceId,int targetId,float amount,DamageType type,float delay,bool cancel)
            { SourceId=sourceId; TargetId=targetId; Amount=amount; Type=type; Delay=delay; CancelOutOfRange=cancel; }
            public int SourceId, TargetId; public float Amount, Delay; public DamageType Type; public bool CancelOutOfRange;
        }
        private struct PendingCast
        {
            public PendingCast(Combatant source, Combatant target, SkillSpec spec)
            { SourceId=source.Id; TargetId=target?.Id??-1; SourceEnemy=source.Enemy; SourceRow=source.Row; SourceColumn=source.Column;
                TargetRow=target?.Row??source.Row; TargetColumn=target?.Column??source.Column;
                SourceStar=source.Star; SourceAttack=source.EffectiveAttack; SourceMagicAttack=source.EffectiveMagicAttack;
                DamageType=source.Definition.AbilityDamageType; Spec=spec; Delay=spec.Windup; Confirmed=false; }
            public int SourceId, TargetId, SourceRow, SourceColumn, TargetRow, TargetColumn, SourceStar; public bool SourceEnemy, Confirmed;
            public float SourceAttack, SourceMagicAttack, Delay;
            public DamageType DamageType; public SkillSpec Spec;
        }
    }

    public sealed class CombatEffect
    {
        public CombatEffect(CombatEffectType type,float value,float remaining,int sourceId)
        { Type=type; Value=value; Remaining=remaining; SourceId=sourceId; }
        public CombatEffectType Type; public float Value, Remaining, TickAccumulator; public int SourceId;
    }

    public sealed class Combatant
    {
        private readonly List<CombatEffect> effects = new List<CombatEffect>();
        private readonly List<EquipmentInstance> equipment = new List<EquipmentInstance>();
        private readonly List<TimedEquipmentShield> timedShields = new List<TimedEquipmentShield>();
        public Combatant(int id, UnitDefinition definition, int star, bool enemy, int row, int column, CombatBonuses bonuses,
            IEnumerable<EquipmentInstance> equipped = null)
        {
            Id=id; Definition=definition; Star=star; Enemy=enemy; Row=row; Column=column;
            if (equipped != null) equipment.AddRange(equipped);
            var multiplier=Mathf.Pow(1.8f,star-1);
            var stats = equipment.Select(item => item.Definition.EquipmentStats).ToList();
            var flatHealth = stats.Sum(value => value.Health);
            var maxHealthPercent = .15f * EquipmentCount(EquipmentEffectKind.BonusMaxHealth) +
                                   .20f * EquipmentCount(EquipmentEffectKind.HealingReductionAura);
            MaxHealth=(definition.BaseStats.maxHealth*multiplier*(1f+bonuses.HealthPercent)+flatHealth)*(1f+maxHealthPercent); Health=MaxHealth;
            Attack=definition.BaseStats.physicalAttack*multiplier*(1f+bonuses.AttackPercent)+stats.Sum(value=>value.Attack)+equipment.Sum(item=>item.PersistentAttack);
            MagicAttack=definition.BaseStats.magicAttack*(1f+bonuses.MagicAttackPercent)+stats.Sum(value=>value.MagicAttack)+equipment.Sum(item=>item.PersistentMagicAttack);
            PhysicalDefense=definition.BaseStats.physicalDefense+bonuses.PhysicalDefense+stats.Sum(value=>value.PhysicalDefense);
            MagicDefense=definition.BaseStats.magicDefense+bonuses.MagicDefense+stats.Sum(value=>value.MagicDefense);
            MaxMana=Mathf.Max(1f,definition.BaseStats.maxMana-bonuses.RequiredManaReduction);
            RequiredManaForNextCast=MaxMana;
            Mana=Mathf.Min(MaxMana,definition.BaseStats.startingMana+stats.Sum(value=>value.StartingMana));
            AttackSpeed=definition.BaseStats.attackSpeed*(1f+bonuses.AttackSpeedPercent+stats.Sum(value=>value.AttackSpeed));
            Mobility=definition.BaseStats.mobility;
            CriticalChance=definition.BaseStats.criticalChance+bonuses.CriticalChance+stats.Sum(value=>value.CriticalChance);
            LifeSteal=definition.BaseStats.lifeSteal+bonuses.LifeSteal;
            AttackRange=definition.BaseStats.attackRange+bonuses.Range;
        }
        public int Id { get; } public UnitDefinition Definition { get; } public int Star { get; } public bool Enemy { get; }
        public int Row { get; set; } public int Column { get; set; } public int CurrentTargetId { get; set; }=-1;
        public float MaxHealth { get; private set; } public float Health { get; set; } public float Shield { get; set; }
        public float Attack { get; } public float MagicAttack { get; } public float PhysicalDefense { get; } public float MagicDefense { get; }
        public float MaxMana { get; } public float Mana { get; set; } public float StoredMana { get; set; }
        public float RequiredManaForNextCast { get; set; }
        public float AttackCooldown { get; set; } public float MoveCooldown { get; set; } public float TankManaCooldown { get; set; }
        public float AttackSpeed { get; } public float Mobility { get; } public float CriticalChance { get; } public float LifeSteal { get; }
        public int AttackRange { get; } public bool Casting { get; set; } public int CastSerial { get; set; }
        public IReadOnlyList<EquipmentInstance> Equipment => equipment;
        public float BonusAttack { get; set; } public float BonusMagicAttack { get; set; }
        public float BonusPhysicalDefense { get; set; } public float BonusMagicDefense { get; set; }
        public float BonusCriticalChance { get; set; } public float BonusMovementSpeed { get; set; }
        public float DamageDealtBonus { get; set; }
        public float PermanentCombatAttackSpeed { get; set; } public int BonusRange { get; set; }
        public int DefenseHitStacks { get; set; } public bool EmergencyTriggered { get; set; }
        public bool VanguardShieldTriggered { get; set; } public bool VanguardShieldEnded { get; private set; }
        public int DemonDeathStacks { get; set; }
        public int GoblAttackStacks { get; set; }
        public int SkillPermanentAttackStacks { get; set; }
        public int ProtectorId { get; set; } = -1;
        public float DamageTransferRatio { get; set; }
        public float DamageTransferRemaining { get; set; }
        public float ProtectionAuraRemaining { get; set; }
        public float ProtectionAuraRatio { get; set; }
        public float TalismanOverhealShield { get; set; }
        public float EquipmentTriggerCooldown { get; set; }
        public float EquipmentSecondAccumulator { get; set; } public float EquipmentAuraAccumulator { get; set; }
        public bool Alive => Health>0f;
        public bool ActionLocked => HasEffect(CombatEffectType.Stun)||HasEffect(CombatEffectType.Airborne);
        public float EffectiveAttack => (Attack+BonusAttack+EffectSum(CombatEffectType.FlatAttackUp))*Mathf.Max(.05f,1f+EffectSum(CombatEffectType.AttackUp)-EffectSum(CombatEffectType.AttackDown));
        public float EffectiveMagicAttack => (MagicAttack+BonusMagicAttack)*Mathf.Max(.05f,1f+EffectSum(CombatEffectType.MagicAttackUp));
        public float EffectiveAttackSpeed => AttackSpeed*Mathf.Max(.05f,1f+PermanentCombatAttackSpeed+EffectSum(CombatEffectType.AttackSpeedUp)-EffectSum(CombatEffectType.Freeze));
        public float MovementSpeedModifier => (Mobility-1f)+BonusMovementSpeed+EffectSum(CombatEffectType.MoveSpeedUp)-EffectSum(CombatEffectType.Slow);
        public float MovementCooldownMultiplier => Mathf.Max(.05f,1f-MovementSpeedModifier);
        public float EffectivePhysicalDefense => Mathf.Max(0f,PhysicalDefense+BonusPhysicalDefense+DefenseHitStacks*2f-EffectSum(CombatEffectType.FlatArmorDown))*Mathf.Max(0f,1f-EffectSum(CombatEffectType.ArmorBreak));
        public float EffectiveMagicDefense => Mathf.Max(0f,MagicDefense+BonusMagicDefense+DefenseHitStacks*2f-EffectSum(CombatEffectType.FlatMagicDefenseDown))*Mathf.Max(0f,1f-EffectSum(CombatEffectType.MagicBreak));
        public int EffectiveAttackRange => AttackRange+BonusRange;
        public float EffectiveCriticalChance => Mathf.Clamp01(CriticalChance + BonusCriticalChance);
        public bool AbilityCanCrit => HasEquipment(EquipmentEffectKind.AbilityCanCrit)||HasEquipment(EquipmentEffectKind.PermanentAttackOnKill)||HasEquipment(EquipmentEffectKind.PermanentMagicOnKill);
        public IReadOnlyList<CombatEffect> Effects => effects;
        public bool HasEquipment(EquipmentEffectKind kind)=>equipment.Any(item=>item.Definition.EquipmentEffect==kind);
        public int EquipmentCount(EquipmentEffectKind kind)=>equipment.Count(item=>item.Definition.EquipmentEffect==kind);
        public bool HasEffect(CombatEffectType type)=>effects.Any(effect=>effect.Type==type&&effect.Remaining>0f);
        public bool HasEffectFromSource(CombatEffectType type,int sourceId)=>effects.Any(effect=>effect.Type==type&&effect.SourceId==sourceId&&effect.Remaining>0f);
        public float EffectSum(CombatEffectType type)=>effects.Where(effect=>effect.Type==type&&effect.Remaining>0f).Sum(effect=>effect.Value);
        public IEnumerable<int> EffectSources(CombatEffectType type)=>effects.Where(effect=>effect.Type==type&&effect.Remaining>0f).Select(effect=>effect.SourceId);
        public void AddEffect(CombatEffectType type,float value,float duration,int sourceId)
        {
            if(HasEffect(CombatEffectType.Invulnerable)&&type!=CombatEffectType.Invulnerable) return;
            if(type==CombatEffectType.Wound)
            {
                var wound=effects.FirstOrDefault(effect=>effect.Type==type);
                if(wound!=null){wound.Remaining+=duration;return;}
            }
            if(type==CombatEffectType.HealingReduction)
            {
                var reduction=effects.FirstOrDefault(effect=>effect.Type==type&&effect.SourceId==sourceId);
                if(reduction!=null){reduction.Remaining=Mathf.Max(reduction.Remaining,duration);reduction.Value=Mathf.Max(reduction.Value,value);return;}
            }
            if(type==CombatEffectType.Stun||type==CombatEffectType.Airborne||type==CombatEffectType.Root||type==CombatEffectType.Silence||
               type==CombatEffectType.Taunt||type==CombatEffectType.Disarm||type==CombatEffectType.Blind||type==CombatEffectType.ManaBurn||
               type==CombatEffectType.Invulnerable||type==CombatEffectType.Untargetable||type==CombatEffectType.Stealth)
            {
                var existing=effects.FirstOrDefault(effect=>effect.Type==type);
                if(existing!=null){existing.Remaining=Mathf.Max(existing.Remaining,duration);existing.Value=Mathf.Max(existing.Value,value);return;}
            }
            effects.Add(new CombatEffect(type,value,duration,sourceId));
        }
        public void AddNonStackingEffect(CombatEffectType type,float value,float duration,int sourceId)
        {
            var existing=effects.FirstOrDefault(effect=>effect.Type==type&&effect.SourceId==sourceId);
            if(existing!=null)
            {
                existing.Value=Mathf.Max(existing.Value,value);
                existing.Remaining=duration;
                return;
            }
            effects.Add(new CombatEffect(type,value,duration,sourceId));
        }
        public void RemoveEffects(CombatEffectType type)=>effects.RemoveAll(effect=>effect.Type==type&&type!=CombatEffectType.Airborne);
        public void RemoveHarmfulEffects(int count)
        {
            if(count<=0)return;
            var harmful=new[]{CombatEffectType.Stun,CombatEffectType.Airborne,CombatEffectType.Root,CombatEffectType.Silence,
                CombatEffectType.Taunt,CombatEffectType.Disarm,CombatEffectType.Blind,CombatEffectType.ManaBurn,
                CombatEffectType.MagicBreak,CombatEffectType.ArmorBreak,CombatEffectType.Freeze,CombatEffectType.Slow,
                CombatEffectType.Wound,CombatEffectType.Vulnerable,CombatEffectType.Mark,CombatEffectType.Bleed,
                CombatEffectType.Poison,CombatEffectType.Burn,CombatEffectType.AttackDown,CombatEffectType.HealingReduction,
                CombatEffectType.FlatArmorDown,CombatEffectType.FlatMagicDefenseDown};
            for(var index=0;index<harmful.Length&&count>0;index++)
            {
                var removed=effects.RemoveAll(effect=>effect.Type==harmful[index]);
                if(removed>0)count--;
            }
        }
        public void RemoveEffectsFromSource(int sourceId)=>effects.RemoveAll(effect=>effect.SourceId==sourceId);
        public void RemoveEffectFromSource(CombatEffectType type,int sourceId)=>effects.RemoveAll(effect=>effect.Type==type&&effect.SourceId==sourceId);
        public void ScaleMaxHealth(float multiplier)
        {
            if(multiplier<=0f)return;
            MaxHealth*=multiplier; Health*=multiplier; Shield*=multiplier;
        }
        public void AddTimedShield(float amount,float duration,bool vanguard=false)
        {
            if(amount<=0f)return;
            Shield+=amount;timedShields.Add(new TimedEquipmentShield(amount,duration,vanguard));
        }
        public void AddOrReplaceSkillShield(string key,float amount,float duration,Action<bool> onExpired=null)
        {
            if(amount<=0f||string.IsNullOrEmpty(key))return;
            var existing=timedShields.FirstOrDefault(value=>value.Key==key);
            if(existing!=null)
            {
                Shield=Mathf.Max(0f,Shield-existing.Amount);
                existing.Amount=Mathf.Max(existing.Amount,amount);
                existing.Remaining=duration;
                existing.OnExpired=onExpired;
                Shield+=existing.Amount;
                return;
            }
            Shield+=amount;
            timedShields.Add(new TimedEquipmentShield(amount,duration,false,key,onExpired));
        }
        public void ConsumeShield(float amount)
        {
            if(amount<=0f)return;
            Shield=Mathf.Max(0f,Shield-amount);
            for(var i=0;i<timedShields.Count&&amount>0f;i++)
            {
                var consumed=Mathf.Min(timedShields[i].Amount,amount);
                timedShields[i].Amount-=consumed;amount-=consumed;
                if(timedShields[i].Vanguard&&timedShields[i].Amount<=0f)VanguardShieldEnded=true;
            }
        }
        public void UpdateTimedShield(float deltaTime)
        {
            for(var i=timedShields.Count-1;i>=0;i--)
            {
                timedShields[i].Remaining-=deltaTime;
                if(timedShields[i].Remaining>0f)continue;
                timedShields[i].OnExpired?.Invoke(timedShields[i].Amount>0f);
                Shield=Mathf.Max(0f,Shield-timedShields[i].Amount);
                if(timedShields[i].Vanguard)VanguardShieldEnded=true;
                timedShields.RemoveAt(i);
            }
        }
        public void UpdateEffects(float deltaTime,Action<CombatEffect> beforeExpire)
        {
            for(var i=effects.Count-1;i>=0;i--){var effect=effects[i];beforeExpire?.Invoke(effect);effect.Remaining-=deltaTime;if(effect.Remaining<=0f)effects.RemoveAt(i);}
        }

        private sealed class TimedEquipmentShield
        {
            public TimedEquipmentShield(float amount,float remaining,bool vanguard,string key=null,Action<bool> onExpired=null)
            {Amount=amount;Remaining=remaining;Vanguard=vanguard;Key=key;OnExpired=onExpired;}
            public float Amount,Remaining; public bool Vanguard; public string Key; public Action<bool> OnExpired;
        }
    }

    public enum CombatVisualEventKind { BasicMelee, BasicProjectile, Skill, Status, Shield, Heal, Control, Zone }

    public readonly struct CombatVisualEvent
    {
        public CombatVisualEvent(CombatVisualEventKind kind, int sourceId, int targetId,
            SkillDelivery delivery, DamageType damageType, CombatEffectType? effectType = null)
        {
            Kind = kind;
            SourceId = sourceId;
            TargetId = targetId;
            Delivery = delivery;
            DamageType = damageType;
            EffectType = effectType;
        }

        public CombatVisualEventKind Kind { get; }
        public int SourceId { get; }
        public int TargetId { get; }
        public SkillDelivery Delivery { get; }
        public DamageType DamageType { get; }
        public CombatEffectType? EffectType { get; }
    }
}
