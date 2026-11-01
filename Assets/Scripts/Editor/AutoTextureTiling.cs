
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Moose.EditorTools
{
    public class AutoTextureTiling : EditorWindow
    {
        private Material sourceMaterial;
        private float metersPerRepeat = 1f;
        private const string OutputFolder = "Assets/Art/Materials/GeneratedTiling";

        [MenuItem("Tools/Auto Texture Tiling")]
        public static void ShowWindow()
        {
            GetWindow<AutoTextureTiling>("Auto Texture Tiling");
        }

        private void OnGUI()
        {
            GUILayout.Label("Auto Texture Tiling", EditorStyles.boldLabel);
            sourceMaterial = (Material)EditorGUILayout.ObjectField("Source Material", sourceMaterial, typeof(Material), false);
            metersPerRepeat = Mathf.Max(0.01f, EditorGUILayout.FloatField("Meters Per Repeat", metersPerRepeat));

            EditorGUILayout.HelpBox("Select floor or ceiling cubes in the Hierarchy. Tiling is calculated from their X/Z dimensions.", MessageType.Info);

            EditorGUI.BeginDisabledGroup(sourceMaterial == null || Selection.gameObjects.Length == 0);
            if (GUILayout.Button("Apply Tiling")) ApplyTiling();
            EditorGUI.EndDisabledGroup();
        }

        private void ApplyTiling()
        {
            EnsureOutputFolder();
            Dictionary<string, Material> generatedMaterials = new Dictionary<string, Material>();
            int count = 0;

            foreach (GameObject obj in Selection.gameObjects)
            {
                MeshRenderer renderer = obj.GetComponent<MeshRenderer>();
                MeshFilter filter = obj.GetComponent<MeshFilter>();
                if (renderer == null || filter == null || filter.sharedMesh == null) continue;

                Vector3 meshSize = filter.sharedMesh.bounds.size;
                Vector3 scale = obj.transform.lossyScale;
                float width = Mathf.Abs(meshSize.x * scale.x);
                float depth = Mathf.Abs(meshSize.z * scale.z);
                if (width <= 0f || depth <= 0f) continue;

                float tilingX = width / metersPerRepeat;
                float tilingY = depth / metersPerRepeat;
                string key = $"{sourceMaterial.name}_{tilingX:F3}_{tilingY:F3}";

                if (!generatedMaterials.TryGetValue(key, out Material material))
                {
                    string path = $"{OutputFolder}/{key}.mat";
                    material = AssetDatabase.LoadAssetAtPath<Material>(path);

                    if (material == null)
                    {
                        material = new Material(sourceMaterial);
                        material.name = key;
                        material.mainTextureScale = new Vector2(tilingX, tilingY);
                        AssetDatabase.CreateAsset(material, path);
                    }

                    generatedMaterials.Add(key, material);
                }

                Undo.RecordObject(renderer, "Apply Automatic Texture Tiling");
                renderer.sharedMaterial = material;
                EditorUtility.SetDirty(renderer);
                count++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Applied automatic tiling to {count} objects.");
        }

        private void EnsureOutputFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Art"))
                AssetDatabase.CreateFolder("Assets", "Art");

            if (!AssetDatabase.IsValidFolder("Assets/Art/Materials"))
                AssetDatabase.CreateFolder("Assets/Art", "Materials");

            if (!AssetDatabase.IsValidFolder(OutputFolder))
                AssetDatabase.CreateFolder("Assets/Art/Materials", "GeneratedTiling");
        }
    }
}