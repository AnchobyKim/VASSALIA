using System;
using System.Collections.Generic;
using System.Linq;
using Vassalia.Content;
using Vassalia.Run;
using UnityEngine;

namespace Vassalia.Combat
{
    public enum EncounterStage { Stage1 = 1, Stage2, Stage3, Stage4, Stage5 }

    public static class EncounterStageUtility
    {
        public const int NodesPerStage = 3;
        public const int StagesPerChapter = 5;

        public static EncounterStage GetStageFromNode(int node)
        {
            if (node < 1 || node > NodesPerStage * StagesPerChapter)
                throw new ArgumentOutOfRangeException(nameof(node), node, "Node must be in the 1..15 chapter range.");
            return (EncounterStage)((node - 1) / NodesPerStage + 1);
        }

        public static Vector2Int GetNodeRange(EncounterStage stage)
        {
            var value = (int)stage;
            if (value < 1 || value > StagesPerChapter)
                throw new ArgumentOutOfRangeException(nameof(stage), stage, "Encounter stage must be Stage1..Stage5.");
            var first = (value - 1) * NodesPerStage + 1;
            return new Vector2Int(first, first + NodesPerStage - 1);
        }
    }

    public enum EnemyBoardCoordinate
    {
        A1, A2, A3, A4, A5, A6, A7, A8,
        B1, B2, B3, B4, B5, B6, B7, B8,
        C1, C2, C3, C4, C5, C6, C7, C8,
        D1, D2, D3, D4, D5, D6, D7, D8
    }

    public static class EnemyBoardCoordinateUtility
    {
        public const int Rows = 4;
        public const int Columns = 8;

        public static bool IsValid(EnemyBoardCoordinate coordinate) =>
            (int)coordinate >= 0 && (int)coordinate < Rows * Columns;

        public static int GetCombatRow(EnemyBoardCoordinate coordinate)
        {
            Validate(coordinate);
            return (int)coordinate / Columns;
        }

        public static int GetCombatColumn(EnemyBoardCoordinate coordinate)
        {
            Validate(coordinate);
            return (int)coordinate % Columns;
        }

        public static string GetLabel(EnemyBoardCoordinate coordinate)
        {
            Validate(coordinate);
            return $"{(char)('A' + GetCombatRow(coordinate))}{GetCombatColumn(coordinate) + 1}";
        }

        private static void Validate(EnemyBoardCoordinate coordinate)
        {
            if (!IsValid(coordinate))
                throw new ArgumentOutOfRangeException(nameof(coordinate), coordinate, "Enemy coordinate must be A1..D8.");
        }
    }

    [Serializable]
    public sealed class EnemySpawnData
    {
        [SerializeField] private EnemyBoardCoordinate coordinate;
        [SerializeField, HideInInspector] private string unitId;
        [SerializeField, Range(1, 3)] private int star = 1;
        [SerializeField, HideInInspector] private List<string> equipmentIds = new List<string>();

        public EnemyBoardCoordinate Coordinate => coordinate;
        public string UnitId => unitId;
        public int Star => star;
        public IReadOnlyList<string> EquipmentIds => equipmentIds;

        public EnemySpawnData() { }

        public EnemySpawnData(EnemyBoardCoordinate coordinate, string unitId, int star,
            IEnumerable<string> equipmentIds = null)
        {
            this.coordinate = coordinate;
            this.unitId = unitId ?? string.Empty;
            this.star = Mathf.Clamp(star, 1, 3);
            this.equipmentIds = (equipmentIds ?? Enumerable.Empty<string>()).Where(id => !string.IsNullOrWhiteSpace(id))
                .Take(3).ToList();
        }
    }

    [CreateAssetMenu(menuName = "VASSALIA/Combat/Enemy Encounter", fileName = "EnemyEncounter")]
    public sealed class EnemyEncounterSO : ScriptableObject
    {
        [SerializeField] private string encounterId;
        [SerializeField] private GameContentCatalog contentCatalog;
        [SerializeField] private List<EnemySpawnData> enemies = new List<EnemySpawnData>();

        public string EncounterId => encounterId;
        public GameContentCatalog ContentCatalog => contentCatalog;
        public IReadOnlyList<EnemySpawnData> Enemies => enemies;

        public IReadOnlyList<string> ValidateData()
        {
            var issues = new List<string>();
            if (string.IsNullOrWhiteSpace(encounterId)) issues.Add("Encounter ID is empty.");
            if (contentCatalog == null) issues.Add("Game Content Catalog is not assigned.");
            var occupied = new HashSet<EnemyBoardCoordinate>();
            for (var i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null) { issues.Add($"Enemy {i + 1} is null."); continue; }
                if (!EnemyBoardCoordinateUtility.IsValid(enemy.Coordinate))
                    issues.Add($"Enemy {i + 1} has an invalid coordinate.");
                else if (!occupied.Add(enemy.Coordinate))
                    issues.Add($"Coordinate {EnemyBoardCoordinateUtility.GetLabel(enemy.Coordinate)} is used more than once.");
                if (string.IsNullOrWhiteSpace(enemy.UnitId)) issues.Add($"Enemy {i + 1} has no Unit.");
                else if (contentCatalog != null && !contentCatalog.TryGetUnit(enemy.UnitId, out _))
                    issues.Add($"Enemy {i + 1} references unknown Unit '{enemy.UnitId}'.");
                if (enemy.Star < 1 || enemy.Star > 3) issues.Add($"Enemy {i + 1} has unsupported Star {enemy.Star}.");
                if (enemy.EquipmentIds.Count > 3) issues.Add($"Enemy {i + 1} has more than three Equipment entries.");
                foreach (var equipmentId in enemy.EquipmentIds)
                    if (!string.IsNullOrWhiteSpace(equipmentId) && !DemoRelicCatalog.EquipmentRelics.Any(item => item.Id == equipmentId))
                        issues.Add($"Enemy {i + 1} references unknown Equipment '{equipmentId}'.");
            }
            return issues;
        }

        public bool TryBuildCombatants(IReadOnlyList<UnitDefinition> runtimeUnits,
            out IReadOnlyList<EnemyCombatantSeed> combatants, out string error)
        {
            var issues = ValidateData().ToList();
            var lookup = (runtimeUnits ?? Array.Empty<UnitDefinition>())
                .Where(unit => unit != null && !string.IsNullOrWhiteSpace(unit.Id))
                .GroupBy(unit => unit.Id, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
            var result = new List<EnemyCombatantSeed>();
            for (var index = 0; index < enemies.Count; index++)
            {
                var spawn = enemies[index];
                if (spawn == null || !lookup.TryGetValue(spawn.UnitId ?? string.Empty, out var unit)) continue;
                var equipment = new List<EquipmentInstance>();
                for (var slot = 0; slot < spawn.EquipmentIds.Count && slot < 3; slot++)
                {
                    var definition = DemoRelicCatalog.EquipmentRelics.FirstOrDefault(item => item.Id == spawn.EquipmentIds[slot]);
                    if (definition != null) equipment.Add(new EquipmentInstance(-100000 - index * 3 - slot, definition));
                }
                result.Add(new EnemyCombatantSeed(unit, spawn.Star, spawn.Coordinate, equipment));
            }
            if (enemies.Count == 0) issues.Add("Encounter has no enemies.");
            if (result.Count != enemies.Count) issues.Add("One or more enemies could not be resolved against runtime content.");
            error = string.Join(" ", issues.Distinct());
            combatants = result;
            return issues.Count == 0;
        }
    }

    public sealed class EnemyCombatantSeed
    {
        public EnemyCombatantSeed(UnitDefinition definition, int star, EnemyBoardCoordinate coordinate,
            IReadOnlyList<EquipmentInstance> equipment = null)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Star = Mathf.Clamp(star, 1, 3);
            Coordinate = coordinate;
            Equipment = equipment ?? Array.Empty<EquipmentInstance>();
        }

        public UnitDefinition Definition { get; }
        public int Star { get; }
        public EnemyBoardCoordinate Coordinate { get; }
        public int Row => EnemyBoardCoordinateUtility.GetCombatRow(Coordinate);
        public int Column => EnemyBoardCoordinateUtility.GetCombatColumn(Coordinate);
        public IReadOnlyList<EquipmentInstance> Equipment { get; }
    }
}
