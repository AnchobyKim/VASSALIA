using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Combat;
using Vassalia.Content;
using Vassalia.Run;
using UnityEditor;
using UnityEngine;

namespace Vassalia.Editor
{
    [CustomEditor(typeof(EnemyEncounterSO))]
    public sealed class EnemyEncounterSOEditor : UnityEditor.Editor
    {
        private SerializedProperty encounterId;
        private SerializedProperty contentCatalog;
        private SerializedProperty enemies;
        private int selectedEnemy = -1;

        private void OnEnable()
        {
            encounterId = serializedObject.FindProperty("encounterId");
            contentCatalog = serializedObject.FindProperty("contentCatalog");
            enemies = serializedObject.FindProperty("enemies");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(encounterId, new GUIContent("Encounter ID"));
            EditorGUILayout.PropertyField(contentCatalog, new GUIContent("Game Content Catalog"));
            EditorGUILayout.Space(6f);
            DrawBoard();
            EditorGUILayout.Space(8f);
            DrawEnemies();
            serializedObject.ApplyModifiedProperties();
            DrawValidation();
        }

        private void DrawBoard()
        {
            EditorGUILayout.LabelField("Enemy Board (A farthest, D nearest)", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(24f);
                for (var column = 1; column <= 8; column++) GUILayout.Label(column.ToString(), EditorStyles.centeredGreyMiniLabel, GUILayout.Width(52f));
            }

            for (var row = 0; row < 4; row++)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Label(((char)('A' + row)).ToString(), EditorStyles.boldLabel, GUILayout.Width(24f), GUILayout.Height(48f));
                    for (var column = 0; column < 8; column++)
                    {
                        var coordinate = (EnemyBoardCoordinate)(row * 8 + column);
                        var index = FindEnemy(coordinate);
                        var label = index < 0 ? "+" : CellLabel(enemies.GetArrayElementAtIndex(index));
                        var previous = GUI.backgroundColor;
                        GUI.backgroundColor = index < 0 ? new Color(.82f, .82f, .82f) : index == selectedEnemy ? new Color(.35f, .8f, 1f) : new Color(1f, .62f, .45f);
                        if (GUILayout.Button(label, GUILayout.Width(52f), GUILayout.Height(48f)))
                        {
                            if (index < 0) index = AddEnemy(coordinate);
                            selectedEnemy = index;
                            enemies.GetArrayElementAtIndex(index).isExpanded = true;
                            GUI.FocusControl(null);
                        }
                        GUI.backgroundColor = previous;
                    }
                }
            }
            EditorGUILayout.HelpBox("Click an empty cell to add an enemy. Click an occupied cell to select its data below.", MessageType.Info);
        }

        private void DrawEnemies()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField($"Enemies ({enemies.arraySize})", EditorStyles.boldLabel);
                if (GUILayout.Button("Add", GUILayout.Width(60f)))
                {
                    var coordinate = Enumerable.Range(0, 32).Select(value => (EnemyBoardCoordinate)value)
                        .FirstOrDefault(value => FindEnemy(value) < 0);
                    if (FindEnemy(coordinate) < 0) selectedEnemy = AddEnemy(coordinate);
                }
            }

            for (var index = 0; index < enemies.arraySize; index++)
            {
                var property = enemies.GetArrayElementAtIndex(index);
                var coordinate = (EnemyBoardCoordinate)property.FindPropertyRelative("coordinate").intValue;
                var title = $"Enemy {index + 1} — {EnemyBoardCoordinateUtility.GetLabel(coordinate)}";
                var oldColor = GUI.backgroundColor;
                if (index == selectedEnemy) GUI.backgroundColor = new Color(.65f, .88f, 1f);
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    GUI.backgroundColor = oldColor;
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        property.isExpanded = EditorGUILayout.Foldout(property.isExpanded, title, true);
                        if (GUILayout.Button("Remove", GUILayout.Width(62f)))
                        {
                            enemies.DeleteArrayElementAtIndex(index);
                            selectedEnemy = Mathf.Clamp(selectedEnemy, -1, enemies.arraySize - 1);
                            break;
                        }
                    }
                    if (!property.isExpanded) continue;
                    DrawCoordinate(index, property.FindPropertyRelative("coordinate"));
                    DrawUnit(property.FindPropertyRelative("unitId"));
                    EditorGUILayout.IntSlider(property.FindPropertyRelative("star"), 1, 3, new GUIContent("Star"));
                    DrawEquipment(property.FindPropertyRelative("equipmentIds"));
                }
            }
        }

        private void DrawCoordinate(int ownIndex, SerializedProperty property)
        {
            var current = (EnemyBoardCoordinate)property.intValue;
            var options = Enumerable.Range(0, 32).Select(value => (EnemyBoardCoordinate)value)
                .Where(value => value == current || !CoordinateUsedByOther(value, ownIndex)).ToList();
            var labels = options.Select(EnemyBoardCoordinateUtility.GetLabel).ToArray();
            var selected = Mathf.Max(0, options.IndexOf(current));
            var next = EditorGUILayout.Popup("Coordinate", selected, labels);
            if (next >= 0 && next < options.Count) property.intValue = (int)options[next];
        }

        private void DrawUnit(SerializedProperty property)
        {
            var catalog = contentCatalog.objectReferenceValue as GameContentCatalog;
            if (catalog == null)
            {
                EditorGUILayout.HelpBox("Assign Game Content Catalog to choose a Unit.", MessageType.Warning);
                return;
            }
            var units = catalog.Units.Where(unit => unit != null).OrderBy(unit => unit.Id, StringComparer.OrdinalIgnoreCase).ToList();
            var labels = new[] { "None" }.Concat(units.Select(unit => unit.Id)).ToArray();
            var selected = units.FindIndex(unit => string.Equals(unit.Id, property.stringValue, StringComparison.OrdinalIgnoreCase)) + 1;
            var next = EditorGUILayout.Popup("Unit", Mathf.Max(0, selected), labels);
            property.stringValue = next <= 0 ? string.Empty : units[next - 1].Id;
        }

        private static void DrawEquipment(SerializedProperty property)
        {
            property.arraySize = 3;
            var definitions = DemoRelicCatalog.EquipmentRelics.OrderBy(item => item.Id, StringComparer.OrdinalIgnoreCase).ToList();
            var labels = new[] { "None" }.Concat(definitions.Select(item => item.Id)).ToArray();
            for (var slot = 0; slot < 3; slot++)
            {
                var item = property.GetArrayElementAtIndex(slot);
                var selected = definitions.FindIndex(value => string.Equals(value.Id, item.stringValue, StringComparison.OrdinalIgnoreCase)) + 1;
                var next = EditorGUILayout.Popup($"Equipment {slot + 1}", Mathf.Max(0, selected), labels);
                item.stringValue = next <= 0 ? string.Empty : definitions[next - 1].Id;
            }
        }

        private void DrawValidation()
        {
            foreach (var issue in ((EnemyEncounterSO)target).ValidateData())
                EditorGUILayout.HelpBox(issue, MessageType.Warning);
        }

        private int AddEnemy(EnemyBoardCoordinate coordinate)
        {
            var index = enemies.arraySize;
            enemies.InsertArrayElementAtIndex(index);
            var property = enemies.GetArrayElementAtIndex(index);
            property.FindPropertyRelative("coordinate").intValue = (int)coordinate;
            property.FindPropertyRelative("unitId").stringValue = string.Empty;
            property.FindPropertyRelative("star").intValue = 1;
            property.FindPropertyRelative("equipmentIds").ClearArray();
            property.isExpanded = true;
            return index;
        }

        private int FindEnemy(EnemyBoardCoordinate coordinate)
        {
            for (var index = 0; index < enemies.arraySize; index++)
                if (enemies.GetArrayElementAtIndex(index).FindPropertyRelative("coordinate").intValue == (int)coordinate) return index;
            return -1;
        }

        private bool CoordinateUsedByOther(EnemyBoardCoordinate coordinate, int ownIndex)
        {
            for (var index = 0; index < enemies.arraySize; index++)
                if (index != ownIndex && enemies.GetArrayElementAtIndex(index).FindPropertyRelative("coordinate").intValue == (int)coordinate) return true;
            return false;
        }

        private static string CellLabel(SerializedProperty enemy)
        {
            var id = enemy.FindPropertyRelative("unitId").stringValue;
            var shortName = string.IsNullOrWhiteSpace(id) ? "Enemy" : id.Length <= 8 ? id : id.Substring(0, 8);
            var star = Mathf.Clamp(enemy.FindPropertyRelative("star").intValue, 1, 3);
            var equipment = enemy.FindPropertyRelative("equipmentIds");
            var count = Enumerable.Range(0, equipment.arraySize).Count(index => !string.IsNullOrWhiteSpace(equipment.GetArrayElementAtIndex(index).stringValue));
            return $"{shortName}\n{new string('★', star)}{(count > 0 ? $"  ◆{count}" : string.Empty)}";
        }
    }
}
