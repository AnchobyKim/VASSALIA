using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Localization;
using Vassalia.Run;
using UnityEngine;
using UnityEngine.UIElements;

namespace Vassalia.Presentation
{
    public sealed class NodeMapGraphView : VisualElement
    {
        private const float ViewWidth = 920f;
        private const float ViewHeight = 1510f;
        private const float ColumnStep = 125f;
        private const float FloorStep = 90f;
        private const float LeftPadding = 85f;
        private const float BottomPadding = 42f;
        private DemoNodeMap map;
        public VisualElement FocusElement { get; private set; }
        public float FocusY { get; private set; }

        public NodeMapGraphView()
        {
            style.width = ViewWidth;
            style.height = ViewHeight;
            style.position = Position.Relative;
            generateVisualContent += DrawConnections;
        }

        public void Rebuild(DemoNodeMap nodeMap, IReadOnlyCollection<int> reachable, Action<int> selected)
        {
            map = nodeMap;
            Clear();
            FocusElement = null;
            FocusY = 0f;
            var focusY = float.MinValue;
            foreach (var node in map.Nodes)
            {
                var button = new Button(() => selected?.Invoke(node.Id))
                {
                    text = DemoLocalization.Get("UI", $"ui.node.{node.Type.ToString().ToLowerInvariant()}")
                };
                var position = PositionFor(node);
                button.style.position = Position.Absolute;
                button.style.left = position.x - 42f;
                button.style.top = position.y - 16f;
                button.style.width = 84f;
                button.style.height = 32f;
                button.style.fontSize = 12;
                button.style.color = Color.white;
                button.style.borderTopLeftRadius = 3;
                button.style.borderTopRightRadius = 3;
                button.style.borderBottomLeftRadius = 3;
                button.style.borderBottomRightRadius = 3;
                var canVisit = reachable.Contains(node.Id);
                button.name = $"MapNode_{node.Id}";
                button.SetEnabled(canVisit);
                button.style.backgroundColor = node.Visited
                    ? new Color(0.12f, 0.32f, 0.24f)
                    : canVisit ? new Color(0.14f, 0.48f, 0.40f) : NodeColor(node.Type);
                Add(button);
                if (canVisit && position.y > focusY)
                {
                    FocusElement = button;
                    focusY = position.y;
                    FocusY = position.y;
                }
            }
            MarkDirtyRepaint();
        }

        private void DrawConnections(MeshGenerationContext context)
        {
            if (map == null) return;
            var painter = context.painter2D;
            painter.lineWidth = 2f;
            painter.strokeColor = new Color(0.42f, 0.47f, 0.52f, 0.72f);
            painter.BeginPath();
            foreach (var node in map.Nodes)
            {
                var start = PositionFor(node);
                foreach (var nextId in node.NextNodeIds)
                {
                    var next = map.GetNode(nextId);
                    if (next == null) continue;
                    painter.MoveTo(start);
                    painter.LineTo(PositionFor(next));
                }
            }
            painter.Stroke();
        }

        private static Vector2 PositionFor(RunMapNode node) => new Vector2(
            LeftPadding + node.Column * ColumnStep,
            ViewHeight - BottomPadding - (node.Floor - 1) * FloorStep);

        private static Color NodeColor(RunNodeType type)
        {
            return type switch
            {
                RunNodeType.Combat => new Color(0.16f, 0.22f, 0.28f),
                RunNodeType.Elite => new Color(0.44f, 0.18f, 0.16f),
                RunNodeType.Boss => new Color(0.57f, 0.11f, 0.13f),
                RunNodeType.Shop => new Color(0.40f, 0.31f, 0.12f),
                RunNodeType.Regroup => new Color(0.15f, 0.34f, 0.29f),
                _ => new Color(0.27f, 0.20f, 0.38f)
            };
        }
    }
}
