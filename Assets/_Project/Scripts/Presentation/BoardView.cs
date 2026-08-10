using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;
using Vassalia.Combat;
using Vassalia.Run;
using UnityEngine;

namespace Vassalia.Presentation
{
    public sealed class BoardView : MonoBehaviour
    {
        private const float BoardPlacementHalfExtent = 0.56f;
        private const float BenchPlacementHalfExtent = 0.56f;

        private readonly List<BoardSlotView> playerSlots = new List<BoardSlotView>();
        private readonly List<BoardSlotView> benchSlots = new List<BoardSlotView>();
        private readonly Dictionary<int, UnitView> unitViews = new Dictionary<int, UnitView>();
        private Transform unitRoot;
        private Transform combatRoot;
        private Transform previewRoot;
        private string previewSignature = string.Empty;

        public IReadOnlyList<BoardSlotView> PlayerSlots => playerSlots;
        public IReadOnlyList<BoardSlotView> BenchSlots => benchSlots;

        public void Build()
        {
            transform.position = Vector3.zero;
            BuildFloor();
            BuildBoard();
            BuildBench();
            unitRoot = new GameObject("Units").transform;
            unitRoot.SetParent(transform, false);
            combatRoot = new GameObject("CombatUnits").transform;
            combatRoot.SetParent(transform, false);
            previewRoot = new GameObject("EnemyPreviewUnits").transform;
            previewRoot.SetParent(transform, false);
        }

        public void Sync(IReadOnlyList<OwnedUnit> units, int selectedInstanceId)
        {
            var activeIds = new HashSet<int>(units.Select(unit => unit.InstanceId));
            foreach (var stale in unitViews.Keys.Where(id => !activeIds.Contains(id)).ToList())
            {
                Destroy(unitViews[stale].gameObject);
                unitViews.Remove(stale);
            }

            foreach (var unit in units)
            {
                if (!unitViews.TryGetValue(unit.InstanceId, out var view))
                {
                    var gameObject = new GameObject($"Unit_{unit.InstanceId}_{unit.Definition.Id}");
                    gameObject.transform.SetParent(unitRoot, false);
                    gameObject.AddComponent<CapsuleCollider>().height = 1.5f;
                    view = gameObject.AddComponent<UnitView>();
                    view.Configure(unit);
                    unitViews.Add(unit.InstanceId, view);
                }

                view.SetEquipment(unit.Equipment);
                view.SetStar(unit.Star);
                view.SetSelected(unit.InstanceId == selectedInstanceId);
                view.transform.position = GetSlot(unit.Zone, unit.Slot).UnitPosition;
            }
        }

        public void SetPlacementHighlights(bool active)
        {
            foreach (var slot in playerSlots)
            {
                slot.SetHighlighted(active);
            }
            foreach (var slot in benchSlots)
            {
                slot.SetHighlighted(active);
            }
        }

        public void SetUnitPreviewPosition(int instanceId, Vector3 position)
        {
            if (unitViews.TryGetValue(instanceId, out var view)) view.transform.position = position;
        }

        public BoardSlotView GetSlot(PlacementZone zone, int slot)
        {
            return zone == PlacementZone.Bench ? benchSlots[slot] : playerSlots[slot];
        }

        public bool TryFindPlacementSlot(Vector3 worldPoint, out BoardSlotView slot)
        {
            slot = null;
            var bestDistance = float.MaxValue;
            FindNearestSlot(playerSlots, worldPoint, BoardPlacementHalfExtent, ref slot, ref bestDistance);
            FindNearestSlot(benchSlots, worldPoint, BenchPlacementHalfExtent, ref slot, ref bestDistance);
            return slot != null;
        }

        public Vector3 GetCellPosition(int row, int column) => new Vector3(column - 3.5f, 0.48f, 3.5f - row);

        public UnitView CreateCombatView(int instanceId, Vassalia.Content.UnitDefinition definition,
            int star, bool enemy, int row, int column)
        {
            var gameObject = new GameObject($"Combat_{(enemy ? "Enemy" : "Player")}_{instanceId}");
            gameObject.transform.SetParent(combatRoot, false);
            var collider = gameObject.AddComponent<CapsuleCollider>();
            collider.height = 1.6f;
            collider.radius = .45f;
            collider.center = new Vector3(0f, .75f, 0f);
            var view = gameObject.AddComponent<UnitView>();
            view.ConfigureCombat(instanceId, definition, star, enemy);
            view.transform.position = GetCellPosition(row, column);
            return view;
        }

        public void SyncEnemyPreview(IReadOnlyList<UnitDefinition> enemies, bool visible)
        {
            var seeds = (enemies ?? new List<UnitDefinition>()).Select((unit, index) => new EnemyCombatantSeed(unit, 1,
                (EnemyBoardCoordinate)(index / 8 * 8 + (index * 2 + 1) % 8))).ToList();
            SyncEnemyPreview(seeds, visible);
        }

        public void SyncEnemyPreview(IReadOnlyList<EnemyCombatantSeed> enemies, bool visible)
        {
            if (previewRoot == null) return;
            previewRoot.gameObject.SetActive(visible);
            if (!visible) return;
            enemies ??= new List<EnemyCombatantSeed>();
            var signature = string.Join("|", enemies.Select(enemy =>
                $"{enemy.Definition.Id}:{enemy.Star}:{(int)enemy.Coordinate}:{string.Join(",", enemy.Equipment.Select(item => item.Definition.Id))}"));
            if (signature == previewSignature) return;
            previewSignature = signature;
            for (var i = previewRoot.childCount - 1; i >= 0; i--) Destroy(previewRoot.GetChild(i).gameObject);

            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                var gameObject = new GameObject($"Preview_Enemy_{i}_{enemy.Definition.Id}_{EnemyBoardCoordinateUtility.GetLabel(enemy.Coordinate)}");
                gameObject.transform.SetParent(previewRoot, false);
                var collider = gameObject.AddComponent<CapsuleCollider>();
                collider.height = 1.6f;
                collider.radius = .45f;
                collider.center = new Vector3(0f, .75f, 0f);
                var view = gameObject.AddComponent<UnitView>();
                view.ConfigureEnemy(20000 + i, enemy.Definition, enemy.Star);
                view.SetEquipment(enemy.Equipment);
                view.transform.position = GetCellPosition(enemy.Row, enemy.Column);
            }
        }

        public void SetPreparationVisible(bool visible)
        {
            if (unitRoot != null) unitRoot.gameObject.SetActive(visible);
        }

        public void ClearCombatViews()
        {
            if (combatRoot == null) return;
            for (var i = combatRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(combatRoot.GetChild(i).gameObject);
            }
        }

        private void BuildFloor()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.SetParent(transform, false);
            floor.transform.position = new Vector3(0f, -0.32f, -0.4f);
            floor.transform.localScale = new Vector3(11.8f, 0.35f, 12.5f);
            floor.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(new Color(0.075f, 0.085f, 0.10f), 0.15f);
        }

        private void BuildBoard()
        {
            var root = new GameObject("Board_8x8").transform;
            root.SetParent(transform, false);
            for (var row = 0; row < 8; row++)
            {
                for (var column = 0; column < 8; column++)
                {
                    var slotIndex = row >= 4 ? (7 - row) * 8 + column : -1;
                    var cell = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cell.name = row >= 4 ? $"Player_{slotIndex:00}" : $"Enemy_{row * 8 + column:00}";
                    cell.transform.SetParent(root, false);
                    cell.transform.position = new Vector3(column - 3.5f, 0f, 3.5f - row);
                    cell.transform.localScale = new Vector3(0.92f, 0.18f, 0.92f);
                    var playerSide = row >= 4;
                    var checker = (row + column) % 2 == 0;
                    var color = playerSide
                        ? checker ? new Color(0.12f, 0.29f, 0.36f) : new Color(0.10f, 0.23f, 0.29f)
                        : checker ? new Color(0.31f, 0.15f, 0.16f) : new Color(0.24f, 0.12f, 0.14f);
                    if (playerSide)
                    {
                        var slot = cell.AddComponent<BoardSlotView>();
                        slot.Configure(PlacementZone.Board, slotIndex, color);
                        playerSlots.Add(slot);
                    }
                    else
                    {
                        cell.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.15f);
                    }
                }
            }

            playerSlots.Sort((a, b) => a.Slot.CompareTo(b.Slot));
        }

        private void BuildBench()
        {
            var root = new GameObject("Bench_9").transform;
            root.SetParent(transform, false);
            for (var i = 0; i < DemoRunState.BenchSize; i++)
            {
                var pedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pedestal.name = $"Bench_{i:00}";
                pedestal.transform.SetParent(root, false);
                pedestal.transform.position = new Vector3((i - 4) * 1.05f, -0.02f, -5.15f);
                pedestal.transform.localScale = new Vector3(0.78f, 0.15f, 0.78f);
                var slot = pedestal.AddComponent<BoardSlotView>();
                slot.Configure(PlacementZone.Bench, i, i % 2 == 0
                    ? new Color(0.22f, 0.25f, 0.30f)
                    : new Color(0.17f, 0.20f, 0.24f));
                benchSlots.Add(slot);
            }
        }

        private static void FindNearestSlot(IEnumerable<BoardSlotView> slots, Vector3 worldPoint,
            float halfExtent, ref BoardSlotView nearest, ref float bestDistance)
        {
            foreach (var candidate in slots)
            {
                var offset = worldPoint - candidate.transform.position;
                if (Mathf.Abs(offset.x) > halfExtent || Mathf.Abs(offset.z) > halfExtent)
                {
                    continue;
                }

                var distance = offset.x * offset.x + offset.z * offset.z;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = candidate;
                }
            }
        }
    }
}
