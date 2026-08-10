using System.Collections.Generic;
using UnityEngine;

namespace Vassalia.Presentation
{
    public static class MaterialFactory
    {
        private static readonly Dictionary<Color, Material> Materials = new Dictionary<Color, Material>();
        private static Material baseMaterial;

        public static Material Create(Color color, float smoothness = 0.25f)
        {
            var key = new Color(color.r, color.g, color.b, smoothness);
            if (Materials.TryGetValue(key, out var material))
            {
                return material;
            }

            baseMaterial ??= Resources.Load<Material>("BaseRuntimeMaterial");
            material = baseMaterial != null
                ? new Material(baseMaterial)
                : new Material(Shader.Find("Sprites/Default"));
            material.color = color;
            material.name = $"Runtime_{ColorUtility.ToHtmlStringRGB(color)}";
            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            Materials.Add(key, material);
            return material;
        }
    }
}
