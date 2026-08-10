using System;
using System.Collections.Generic;
using System.Linq;

namespace Vassalia.Run
{
    public enum RunNodeType { Combat, Elite, Boss, Shop, Regroup, Event }

    public sealed class RunMapNode
    {
        public RunMapNode(int id, int floor, int column, RunNodeType type)
        {
            Id = id;
            Floor = floor;
            Column = column;
            Type = type;
        }

        public int Id { get; }
        public int Floor { get; }
        public int Column { get; }
        public RunNodeType Type { get; set; }
        public bool Visited { get; set; }
        public List<int> NextNodeIds { get; } = new List<int>();
    }

    public sealed class DemoNodeMap
    {
        public const int FloorCount = 16;
        public const int ColumnCount = 7;

        private readonly List<RunMapNode> nodes;
        private readonly Dictionary<int, RunMapNode> lookup;

        private DemoNodeMap(List<RunMapNode> nodes, int eliteTarget, int shopTarget)
        {
            this.nodes = nodes;
            lookup = nodes.ToDictionary(node => node.Id);
            EliteTargetPerRoute = eliteTarget;
            ShopTargetPerRoute = shopTarget;
        }

        public IReadOnlyList<RunMapNode> Nodes => nodes;
        public int EliteTargetPerRoute { get; }
        public int ShopTargetPerRoute { get; }

        public RunMapNode GetNode(int id) => lookup.TryGetValue(id, out var node) ? node : null;

        public IReadOnlyList<RunMapNode> GetFloor(int floor) => nodes
            .Where(node => node.Floor == floor)
            .OrderBy(node => node.Column)
            .ToList();

        public IReadOnlyList<RunMapNode> GetStartingNodes() => GetFloor(1);

        public bool ChangeFollowingNodesToElite(int nodeId, out bool alreadyElite)
        {
            alreadyElite = false;
            var node = GetNode(nodeId);
            if (node == null || node.NextNodeIds.Count == 0)
            {
                return false;
            }

            var following = node.NextNodeIds.Select(GetNode).Where(candidate => candidate != null).ToList();
            if (following.Any(candidate => candidate.Type == RunNodeType.Boss))
            {
                return false;
            }

            alreadyElite = following.All(candidate => candidate.Type == RunNodeType.Elite);
            foreach (var candidate in following)
            {
                candidate.Type = RunNodeType.Elite;
            }
            return true;
        }

        public bool ChangeNodeType(int nodeId, RunNodeType expectedType, RunNodeType replacementType)
        {
            var node = GetNode(nodeId);
            if (node == null || node.Visited || node.Type != expectedType || replacementType == RunNodeType.Boss)
                return false;
            node.Type = replacementType;
            return true;
        }

        public static DemoNodeMap Create(int seed, int chapter)
        {
            var random = new RunRandom(unchecked(seed * 397 ^ chapter * 7919 ^ 0x4D4150));
            var eliteTarget = RollEliteTarget(random);
            var shopTarget = random.Range(0, 10) < 7 ? 1 : 2;
            var eliteFloors = PickEliteFloors(random, eliteTarget);
            var optionalShopFloor = shopTarget == 2 ? PickOptionalShopFloor(random, eliteFloors) : -1;
            var nodes = new List<RunMapNode>();

            for (var floor = 1; floor <= FloorCount; floor++)
            {
                if (floor == FloorCount)
                {
                    nodes.Add(new RunMapNode(NodeId(floor, 3), floor, 3, RunNodeType.Boss));
                    continue;
                }

                var columns = PickColumns(random, random.Range(3, 6));
                foreach (var column in columns)
                {
                    nodes.Add(new RunMapNode(NodeId(floor, column), floor, column,
                        PickNodeType(random, chapter, floor, eliteFloors, optionalShopFloor)));
                }
            }

            ConnectFloors(nodes);
            return new DemoNodeMap(nodes, eliteTarget, shopTarget);
        }

        private static int RollEliteTarget(RunRandom random)
        {
            var roll = random.Range(0, 100);
            if (roll < 10) return 0;
            if (roll < 30) return 1;
            if (roll < 80) return 2;
            return 3;
        }

        private static HashSet<int> PickEliteFloors(RunRandom random, int count)
        {
            if (count == 0) return new HashSet<int>();
            var patterns = count == 1
                ? new[] { new[] { 5 }, new[] { 6 }, new[] { 7 }, new[] { 11 }, new[] { 12 }, new[] { 13 } }
                : count == 2
                    ? new[] { new[] { 5, 11 }, new[] { 6, 12 }, new[] { 7, 13 }, new[] { 5, 13 } }
                    : new[] { new[] { 5, 11, 13 }, new[] { 5, 7, 12 }, new[] { 6, 11, 13 } };
            return new HashSet<int>(patterns[random.Range(0, patterns.Length)]);
        }

        private static int PickOptionalShopFloor(RunRandom random, HashSet<int> eliteFloors)
        {
            var candidates = new[] { 3, 4, 6, 7, 11, 12, 13, 14 }
                .Where(floor => !eliteFloors.Contains(floor))
                .ToList();
            return candidates[random.Range(0, candidates.Count)];
        }

        private static RunNodeType PickNodeType(RunRandom random, int chapter, int floor,
            HashSet<int> eliteFloors, int optionalShopFloor)
        {
            if (floor == 1 || chapter == 1 && floor == 2) return RunNodeType.Combat;
            if (floor == 9 || floor == optionalShopFloor) return RunNodeType.Shop;
            if (floor == 15) return RunNodeType.Regroup;
            if (eliteFloors.Contains(floor)) return RunNodeType.Elite;
            var roll = random.Range(0, 100);
            return roll < 58 ? RunNodeType.Combat : roll < 83 ? RunNodeType.Event : RunNodeType.Regroup;
        }

        private static IReadOnlyList<int> PickColumns(RunRandom random, int count)
        {
            var columns = Enumerable.Range(0, ColumnCount).ToList();
            for (var i = columns.Count - 1; i > 0; i--)
            {
                var swap = random.Range(0, i + 1);
                (columns[i], columns[swap]) = (columns[swap], columns[i]);
            }
            return columns.Take(count).OrderBy(column => column).ToList();
        }

        private static void ConnectFloors(List<RunMapNode> nodes)
        {
            for (var floor = 1; floor < FloorCount; floor++)
            {
                var current = nodes.Where(node => node.Floor == floor).OrderBy(node => node.Column).ToList();
                var next = nodes.Where(node => node.Floor == floor + 1).OrderBy(node => node.Column).ToList();

                for (var i = 0; i < current.Count; i++)
                {
                    var target = current.Count == 1 ? 0f : i * (next.Count - 1f) / (current.Count - 1f);
                    AddConnection(current[i], next[(int)Math.Floor(target)]);
                    AddConnection(current[i], next[(int)Math.Ceiling(target)]);
                }

                for (var i = 0; i < next.Count; i++)
                {
                    if (current.Any(node => node.NextNodeIds.Contains(next[i].Id))) continue;
                    var source = next.Count == 1 ? 0 : (int)Math.Round(i * (current.Count - 1f) / (next.Count - 1f));
                    AddConnection(current[source], next[i]);
                }
            }
        }

        private static void AddConnection(RunMapNode source, RunMapNode destination)
        {
            if (!source.NextNodeIds.Contains(destination.Id)) source.NextNodeIds.Add(destination.Id);
        }

        private static int NodeId(int floor, int column) => floor * 10 + column;
    }
}
