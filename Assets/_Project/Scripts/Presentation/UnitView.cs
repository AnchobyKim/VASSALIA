using Vassalia.Content;
using System;
using Vassalia.Run;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Vassalia.Presentation
{
    public sealed class UnitView : MonoBehaviour
    {
        private GameObject selectionRing;
        private Canvas resourceCanvas;
        private Image healthFill;
        private Image manaFill;
        private TextMeshProUGUI starText;
        private readonly Image[] equipmentSlotImages = new Image[3];
        private readonly EquipmentMarkerView[] equipmentSlotMarkers = new EquipmentMarkerView[3];
        private IReadOnlyList<EquipmentInstance> equipment = Array.Empty<EquipmentInstance>();

        public int InstanceId { get; private set; }
        public bool IsEnemy { get; private set; }
        public UnitDefinition Definition { get; private set; }
        public int Star { get; private set; }
        public IReadOnlyList<EquipmentInstance> Equipment => equipment;

        public void Configure(OwnedUnit unit)
        {
            ConfigureInternal(unit.InstanceId, unit.Definition, unit.Star, false);
            SetEquipment(unit.Equipment);
        }
        public void ConfigureEnemy(int instanceId, UnitDefinition definition, int star) => ConfigureInternal(instanceId, definition, star, true);
        public void ConfigureCombat(int instanceId, UnitDefinition definition, int star, bool enemy) => ConfigureInternal(instanceId, definition, star, enemy);

        private void ConfigureInternal(int instanceId, UnitDefinition definition, int star, bool enemy)
        {
            InstanceId = instanceId;
            Definition = definition;
            IsEnemy = enemy;
            BuildShape(definition, enemy);
            BuildResourceUi();
            SetStar(star);
            SetHealth(1f);
            SetMana(0f);
        }

        public void SetHealth(float normalized)
        {
            SetBarFill(healthFill, normalized);
        }

        public void SetHealth(float current, float maximum) => SetHealth(NormalizeResource(current, maximum));

        public void SetMana(float normalized)
        {
            SetBarFill(manaFill, normalized);
        }

        public void SetMana(float current, float maximum) => SetMana(NormalizeResource(current, maximum));

        public static float NormalizeResource(float current, float maximum) =>
            maximum <= 0f ? 0f : Mathf.Clamp01(current / maximum);

        public void SetSelected(bool selected)
        {
            if (selectionRing != null) selectionRing.SetActive(selected);
        }

        public void FaceTowards(Vector3 worldPosition, float maxDegreesDelta)
        {
            var direction = worldPosition - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;
            var targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation,
                Mathf.Max(0f, maxDegreesDelta));
        }

        public void SetStar(int star)
        {
            Star = star;
            if (starText != null) starText.text = $"{star}★";
        }

        private void LateUpdate()
        {
            var camera = Camera.main;
            if (resourceCanvas != null && camera != null)
                resourceCanvas.transform.rotation = camera.transform.rotation;
        }

        private void BuildShape(UnitDefinition definition, bool enemy)
        {
            foreach (Transform child in transform) Destroy(child.gameObject);

            var bodyType = definition.Role switch
            {
                CombatRole.Tank => PrimitiveType.Cube,
                CombatRole.Assassin => PrimitiveType.Cylinder,
                CombatRole.Mage => PrimitiveType.Sphere,
                CombatRole.Support => PrimitiveType.Capsule,
                _ => PrimitiveType.Capsule
            };
            var body = GameObject.CreatePrimitive(bodyType);
            body.name = "Body";
            body.transform.SetParent(transform, false);
            body.transform.localPosition = new Vector3(0f, 0.48f, 0f);
            body.transform.localScale = definition.Role == CombatRole.Tank
                ? new Vector3(0.72f, 0.78f, 0.72f)
                : new Vector3(0.58f, 0.72f, 0.58f);
            Destroy(body.GetComponent<Collider>());
            body.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(
                enemy ? new Color(0.70f, 0.16f, 0.13f) : CostColor(definition.Cost), 0.45f);

            var facingMarker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            facingMarker.name = "FacingMarker";
            facingMarker.transform.SetParent(transform, false);
            facingMarker.transform.localPosition = new Vector3(0f, 0.72f, 0.34f);
            facingMarker.transform.localScale = new Vector3(0.16f, 0.16f, 0.22f);
            facingMarker.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(
                enemy ? new Color(1f, 0.62f, 0.48f) : new Color(0.75f, 0.94f, 1f), 0.25f);
            Destroy(facingMarker.GetComponent<Collider>());

            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "TeamMarker";
            marker.transform.SetParent(transform, false);
            marker.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            marker.transform.localScale = new Vector3(0.78f, 0.04f, 0.78f);
            marker.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(enemy
                ? new Color(0.95f, 0.28f, 0.20f)
                : new Color(0.20f, 0.72f, 0.92f), 0.3f);
            Destroy(marker.GetComponent<Collider>());

            selectionRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            selectionRing.name = "Selection";
            selectionRing.transform.SetParent(transform, false);
            selectionRing.transform.localPosition = new Vector3(0f, 0.11f, 0f);
            selectionRing.transform.localScale = new Vector3(0.95f, 0.025f, 0.95f);
            selectionRing.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(new Color(1f, 0.82f, 0.20f), 0.65f);
            Destroy(selectionRing.GetComponent<Collider>());
            selectionRing.SetActive(false);
        }

        private void BuildResourceUi()
        {
            var canvasObject = new GameObject("UnitResourceUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, 1.52f, 0f);
            canvasObject.transform.localScale = Vector3.one * 0.01f;
            resourceCanvas = canvasObject.GetComponent<Canvas>();
            resourceCanvas.renderMode = RenderMode.WorldSpace;
            resourceCanvas.sortingOrder = 20;
            var canvasRect = canvasObject.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(118f, 54f);

            var starBackground = CreateImage("StarBackground", canvasRect, new Color(0.22f, 0.23f, 0.26f), new Vector2(0f, 16f), new Vector2(30f, 38f));
            var textObject = new GameObject("StarText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(starBackground.transform, false);
            var textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            starText = textObject.GetComponent<TextMeshProUGUI>();
            starText.alignment = TextAlignmentOptions.Center;
            starText.fontSize = 16f;
            starText.fontStyle = FontStyles.Bold;
            starText.color = new Color(1f, 0.82f, 0.22f);

            var hpBackground = CreateImage("HealthBackground", canvasRect, new Color(0.25f, 0.26f, 0.29f), new Vector2(34f, 36f), new Vector2(82f, 16f));
            healthFill = CreateFill("HealthFill", hpBackground.rectTransform, IsEnemy
                ? new Color(0.92f, 0.20f, 0.16f)
                : new Color(0.18f, 0.78f, 0.34f));

            var manaBackground = CreateImage("ManaBackground", canvasRect, new Color(0.25f, 0.26f, 0.29f), new Vector2(34f, 20f), new Vector2(82f, 10f));
            manaFill = CreateFill("ManaFill", manaBackground.rectTransform, new Color(0.12f, 0.42f, 0.95f));

            for (var i = 0; i < equipmentSlotImages.Length; i++)
            {
                var slot = CreateImage($"EquipmentSlot_{i}", canvasRect, new Color(0.10f, 0.12f, 0.15f, 0.96f),
                    new Vector2(34f + i * 28f, 0f), new Vector2(26f, 16f));
                slot.preserveAspect = true;
                var collider = slot.gameObject.AddComponent<BoxCollider>();
                collider.size = new Vector3(26f, 16f, 1f);
                collider.enabled = false;
                equipmentSlotImages[i] = slot;
                equipmentSlotMarkers[i] = slot.gameObject.AddComponent<EquipmentMarkerView>();
            }
        }

        public void SetEquipment(IReadOnlyList<EquipmentInstance> equipment)
        {
            this.equipment = equipment ?? Array.Empty<EquipmentInstance>();
            for (var i = 0; i < equipmentSlotImages.Length; i++)
            {
                var item = i < this.equipment.Count ? this.equipment[i] : null;
                var image = equipmentSlotImages[i];
                if (image == null) continue;
                image.sprite = item == null ? null : EquipmentIconProvider.Load(item.Definition);
                image.color = item == null ? new Color(0.10f, 0.12f, 0.15f, 0.96f) :
                    image.sprite != null ? Color.white : EquipmentIconProvider.FallbackColor(item.Definition.Rarity);
                equipmentSlotMarkers[i].Configure(item);
                var collider = image.GetComponent<BoxCollider>();
                if (collider != null) collider.enabled = item != null;
            }
        }

        private static Image CreateImage(string name, RectTransform parent, Color color, Vector2 position, Vector2 size)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);
            var rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            var image = gameObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static Image CreateFill(string name, RectTransform parent, Color color)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            gameObject.transform.SetParent(parent, false);
            var rect = gameObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = gameObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static void SetBarFill(Image image, float normalized)
        {
            if (image == null) return;
            var rect = image.rectTransform;
            rect.anchorMax = new Vector2(Mathf.Clamp01(normalized), 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Color CostColor(int cost)
        {
            return cost switch
            {
                1 => new Color(0.48f, 0.54f, 0.58f),
                2 => new Color(0.16f, 0.66f, 0.35f),
                3 => new Color(0.18f, 0.46f, 0.88f),
                4 => new Color(0.68f, 0.30f, 0.82f),
                _ => new Color(0.94f, 0.62f, 0.16f)
            };
        }
    }

    public static class EquipmentIconProvider
    {
        public static Sprite Load(RelicDefinition definition) => definition == null
            ? null
            : Resources.Load<Sprite>($"EquipmentIcons/{definition.Id}");

        public static Color FallbackColor(RelicRarity rarity) => rarity == RelicRarity.Legendary
            ? new Color(1f, .84f, .18f)
            : rarity == RelicRarity.Rare ? new Color(.25f, .55f, 1f) : new Color(.72f, .76f, .80f);
    }

}
