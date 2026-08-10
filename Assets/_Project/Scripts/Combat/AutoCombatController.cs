using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;
using Vassalia.Presentation;
using Vassalia.Run;
using UnityEngine;

namespace Vassalia.Combat
{
    public sealed class AutoCombatController : MonoBehaviour
    {
        private readonly Dictionary<int, UnitView> views = new Dictionary<int, UnitView>();
        private readonly Dictionary<int, int> attackFacingTargets = new Dictionary<int, int>();
        private readonly Dictionary<int, float> attackFacingUntil = new Dictionary<int, float>();
        private BoardView board;
        private CombatSimulation simulation;
        private CombatPrimitiveVfx primitiveVfx;
        private bool completionSent;

        public event Action<bool, bool> Completed;
        public int PlayerCasualties => simulation == null ? 0 : simulation.Units.Count(unit => !unit.Enemy && !unit.Alive);
        public bool BountyKilled => simulation != null && simulation.BountyKilled;

        public bool TryGetCombatant(int instanceId, out Combatant combatant)
        {
            combatant = simulation?.Units.FirstOrDefault(unit => unit.Id == instanceId);
            return combatant != null;
        }

        public void Begin(BoardView boardView, DemoRunState state, IReadOnlyList<EnemyCombatantSeed> authoredEnemies = null)
        {
            board = boardView;
            board.SetPreparationVisible(false);
            board.ClearCombatViews();
            views.Clear();
            attackFacingTargets.Clear();
            attackFacingUntil.Clear();
            var enemies = authoredEnemies ?? BuildLegacyEncounterSeeds(state);
            simulation = new CombatSimulation(state.Seed + state.Chapter * 100 + state.Node,
                state.OwnedUnits, enemies, state.PendingCombatDamageRatio, state.OwnedRelics, state.Gold,
                state.EarlyCombatProtectionEnabled, state.RoyalCrestSynergyTag);
            primitiveVfx = board.GetComponent<CombatPrimitiveVfx>();
            if (primitiveVfx == null) primitiveVfx = board.gameObject.AddComponent<CombatPrimitiveVfx>();
            simulation.VisualEvent += OnVisualEvent;
            foreach (var unit in simulation.Units)
            {
                var view = board.CreateCombatView(unit.Id, unit.Definition, unit.Star, unit.Enemy, unit.Row, unit.Column);
                view.SetEquipment(unit.Equipment);
                views[unit.Id] = view;
            }
            completionSent = false;
            enabled = true;
        }

        private void OnVisualEvent(CombatVisualEvent visualEvent)
        {
            if (!views.TryGetValue(visualEvent.SourceId, out var source) ||
                !views.TryGetValue(visualEvent.TargetId, out var target)) return;
            if (visualEvent.SourceId != visualEvent.TargetId)
            {
                attackFacingTargets[visualEvent.SourceId] = visualEvent.TargetId;
                attackFacingUntil[visualEvent.SourceId] = Time.time + .25f;
                source.FaceTowards(target.transform.position, 360f);
            }
            primitiveVfx?.Play(visualEvent, source, target);
        }

        private void Update()
        {
            if (simulation == null || completionSent) return;
            simulation.Update(Time.deltaTime);
            foreach (var unit in simulation.Units)
            {
                var view = views[unit.Id];
                view.transform.position = Vector3.Lerp(view.transform.position,
                    board.GetCellPosition(unit.Row, unit.Column), Mathf.Clamp01(Time.deltaTime * 10f));
                var facingTargetId = unit.CurrentTargetId;
                if (attackFacingUntil.TryGetValue(unit.Id, out var lockedUntil) && Time.time < lockedUntil &&
                    attackFacingTargets.TryGetValue(unit.Id, out var lockedTargetId))
                    facingTargetId = lockedTargetId;
                if (unit.Alive && facingTargetId >= 0 &&
                    views.TryGetValue(facingTargetId, out var targetView) && targetView.gameObject.activeSelf)
                {
                    view.FaceTowards(targetView.transform.position, 720f * Time.deltaTime);
                }
                else if (attackFacingUntil.ContainsKey(unit.Id))
                {
                    attackFacingUntil.Remove(unit.Id);
                    attackFacingTargets.Remove(unit.Id);
                }
                view.SetHealth(unit.Health, unit.MaxHealth);
                view.SetMana(unit.Mana, unit.MaxMana);
                view.gameObject.SetActive(unit.Alive);
            }
            if (!simulation.IsComplete) return;
            completionSent = true;
            Invoke(nameof(Finish), 0.8f);
        }

        private void Finish()
        {
            if (simulation != null) simulation.VisualEvent -= OnVisualEvent;
            board.ClearCombatViews();
            attackFacingTargets.Clear();
            attackFacingUntil.Clear();
            board.SetPreparationVisible(true);
            Completed?.Invoke(simulation.PlayerWon, simulation.Stalemate);
            simulation = null;
            enabled = false;
        }

        public static IReadOnlyList<UnitDefinition> BuildEncounter(DemoRunState state)
        {
            var difficultyBonus = state.CurrentNodeType == RunNodeType.Boss ? 3 : state.CurrentNodeType == RunNodeType.Elite ? 2 : 0;
            var count = Mathf.Clamp(1 + state.Node / 3 + difficultyBonus, 1, 8);
            var maxCost = state.Chapter == 1 ? Mathf.Clamp(1 + state.Node / 5 + difficultyBonus / 2, 1, 5) : 5;
            var result = new List<UnitDefinition>(count);
            for (var i = 0; i < count; i++)
            {
                var index = (state.Node * 7 + i * 11 + state.Chapter * 3) % state.Units.Count;
                for (var step = 0; step < state.Units.Count; step++)
                {
                    var candidate = state.Units[(index + step) % state.Units.Count];
                    if (candidate.Cost <= maxCost) { result.Add(candidate); break; }
                }
            }
            return result;
        }

        public static IReadOnlyList<EnemyCombatantSeed> BuildLegacyEncounterSeeds(DemoRunState state)
        {
            return BuildEncounter(state).Select((unit, index) => new EnemyCombatantSeed(unit, 1,
                (EnemyBoardCoordinate)(index / 8 * 8 + (index * 2 + 1) % 8))).ToList();
        }
    }
}
