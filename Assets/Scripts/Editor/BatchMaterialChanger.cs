using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace Moose.EditorTools
{
    public class BatchMaterialChanger : EditorWindow
    {
        private Material targetMaterial;
        private bool includeChildren = true;

        [MenuItem("Tools/Batch Material Changer")]
        public static void ShowWindow()
        {
            GetWindow<BatchMaterialChanger>("Material Changer");
        }

        private void OnGUI()
        {
            GUILayout.Label("Batch Material Changer", EditorStyles.boldLabel);

            targetMaterial = (Material)EditorGUILayout.ObjectField(
                "Target Material",
                targetMaterial,
                typeof(Material),
                false
            );

            includeChildren = EditorGUILayout.Toggle(
                "Include Children",
                includeChildren
            );

            GUILayout.Space(10);

            EditorGUI.BeginDisabledGroup(
                targetMaterial == null || Selection.gameObjects.Length == 0
            );

            if (GUILayout.Button("Apply Material"))
            {
                ApplyMaterial();
            }

            EditorGUI.EndDisabledGroup();
        }

        private void ApplyMaterial()
        {
            HashSet<Renderer> renderers = new HashSet<Renderer>();

            foreach (GameObject obj in Selection.gameObjects)
            {
                if (includeChildren)
                {
                    foreach (Renderer renderer in
                        obj.GetComponentsInChildren<Renderer>(true))
                    {
                        renderers.Add(renderer);
                    }
                }
                else
                {
                    Renderer renderer = obj.GetComponent<Renderer>();

                    if (renderer != null)
                        renderers.Add(renderer);
                }
            }

            int count = 0;

            foreach (Renderer renderer in renderers)
            {
                Undo.RecordObject(renderer, "Batch Change Material");

                Material[] materials = renderer.sharedMaterials;

                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = targetMaterial;
                }

                renderer.sharedMaterials = materials;

                EditorUtility.SetDirty(renderer);
                count++;
            }

            Debug.Log($"Changed materials on {count} renderers.");
        }
    }
}