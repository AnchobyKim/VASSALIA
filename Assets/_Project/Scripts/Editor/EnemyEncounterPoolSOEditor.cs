using System.Linq;
using Vassalia.Combat;
using UnityEditor;
using UnityEngine;

namespace Vassalia.Editor
{
    [CustomEditor(typeof(EnemyEncounterPoolSO))]
    public sealed class EnemyEncounterPoolSOEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("chapter"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("encounterKind"), new GUIContent("Encounter Kind"));
            var kind = (EnemyEncounterKind)serializedObject.FindProperty("encounterKind").intValue;
            if (kind != EnemyEncounterKind.Boss)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("stage"));
            var stage = (EncounterStage)serializedObject.FindProperty("stage").intValue;
            if (kind == EnemyEncounterKind.Boss)
            {
                using (new EditorGUI.DisabledScope(true)) EditorGUILayout.TextField("Node", "Boss node (Stage ignored)");
            }
            else if ((int)stage >= 1 && (int)stage <= 5)
            {
                var range = EncounterStageUtility.GetNodeRange(stage);
                using (new EditorGUI.DisabledScope(true))
                    EditorGUILayout.TextField("Node Range", $"{range.x} ~ {range.y}");
            }
            EditorGUILayout.PropertyField(serializedObject.FindProperty("encounters"), true);
            serializedObject.ApplyModifiedProperties();

            var pool = (EnemyEncounterPoolSO)target;
            foreach (var issue in pool.ValidateData()) EditorGUILayout.HelpBox(issue, MessageType.Warning);
            var duplicateCount = AssetDatabase.FindAssets("t:EnemyEncounterPoolSO")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<EnemyEncounterPoolSO>)
                .Count(candidate => candidate != null && candidate.Chapter == pool.Chapter &&
                                    candidate.EncounterKind == pool.EncounterKind &&
                                    (pool.EncounterKind == EnemyEncounterKind.Boss || candidate.Stage == pool.Stage));
            if (duplicateCount > 1)
                EditorGUILayout.HelpBox($"{duplicateCount} pools use the same Chapter + Kind + Stage key. Runtime selection rejects duplicates.", MessageType.Error);
        }
    }
}
