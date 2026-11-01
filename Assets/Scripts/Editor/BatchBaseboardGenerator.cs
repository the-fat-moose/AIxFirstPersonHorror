
using UnityEngine;
using UnityEditor;

namespace Moose.EditorTools
{
    public class BatchBaseboardGenerator : EditorWindow
    {
        private Material baseboardMaterial;

        private float height = 0.12f;
        private float thickness = 0.03f;

        [MenuItem("Tools/Batch Baseboard Generator")]
        public static void ShowWindow()
        {
            GetWindow<BatchBaseboardGenerator>("Baseboard Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Batch Baseboard Generator", EditorStyles.boldLabel);

            baseboardMaterial = (Material)EditorGUILayout.ObjectField(
                "Baseboard Material",
                baseboardMaterial,
                typeof(Material),
                false
            );

            height = EditorGUILayout.FloatField("Height", height);
            thickness = EditorGUILayout.FloatField("Thickness", thickness);

            height = Mathf.Max(0.01f, height);
            thickness = Mathf.Max(0.005f, thickness);

            EditorGUI.BeginDisabledGroup(
                baseboardMaterial == null ||
                Selection.gameObjects.Length == 0
            );

            if (GUILayout.Button("Generate Baseboards"))
                GenerateBaseboards();

            EditorGUI.EndDisabledGroup();
        }

        private void GenerateBaseboards()
        {
            int count = 0;

            foreach (GameObject wall in Selection.gameObjects)
            {
                if (wall.GetComponent<MeshFilter>() == null)
                    continue;

                // Prevent duplicate baseboard groups.
                if (wall.transform.Find("Baseboards") != null)
                    continue;

                Vector3 scale = wall.transform.lossyScale;

                float width = Mathf.Abs(scale.x);
                float depth = Mathf.Abs(scale.z);
                float wallHeight = Mathf.Abs(scale.y);

                // Create a parent container.
                GameObject group = new GameObject("Baseboards");

                Undo.RegisterCreatedObjectUndo(
                    group,
                    "Generate Baseboards"
                );

                group.transform.SetParent(wall.transform, false);

                // Convert desired world dimensions to local dimensions.
                float localHeight = height / wallHeight;
                float localThicknessX = thickness / width;
                float localThicknessZ = thickness / depth;

                // Position the baseboards at the bottom of the wall.
                float y = -0.5f + localHeight * 0.5f;

                // Front (+Z)
                CreateBaseboard(
                    group.transform,
                    "Front",
                    new Vector3(
                        0f,
                        y,
                        0.5f + localThicknessZ * 0.5f
                    ),
                    new Vector3(
                        1f + localThicknessX * 2f,
                        localHeight,
                        localThicknessZ
                    )
                );

                // Back (-Z)
                CreateBaseboard(
                    group.transform,
                    "Back",
                    new Vector3(
                        0f,
                        y,
                        -0.5f - localThicknessZ * 0.5f
                    ),
                    new Vector3(
                        1f + localThicknessX * 2f,
                        localHeight,
                        localThicknessZ
                    )
                );

                // Left (-X)
                CreateBaseboard(
                    group.transform,
                    "Left",
                    new Vector3(
                        -0.5f - localThicknessX * 0.5f,
                        y,
                        0f
                    ),
                    new Vector3(
                        localThicknessX,
                        localHeight,
                        1f
                    )
                );

                // Right (+X)
                CreateBaseboard(
                    group.transform,
                    "Right",
                    new Vector3(
                        0.5f + localThicknessX * 0.5f,
                        y,
                        0f
                    ),
                    new Vector3(
                        localThicknessX,
                        localHeight,
                        1f
                    )
                );

                count++;
            }

            Debug.Log(
                $"Generated baseboards around {count} walls."
            );
        }

        private void CreateBaseboard(
            Transform parent,
            string name,
            Vector3 position,
            Vector3 scale)
        {
            GameObject baseboard =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            baseboard.name = name;

            Undo.RegisterCreatedObjectUndo(
                baseboard,
                "Generate Baseboard"
            );

            baseboard.transform.SetParent(parent, false);
            baseboard.transform.localPosition = position;
            baseboard.transform.localScale = scale;

            MeshRenderer renderer =
                baseboard.GetComponent<MeshRenderer>();

            renderer.sharedMaterial = baseboardMaterial;

            // Baseboards are decorative.
            Collider collider =
                baseboard.GetComponent<Collider>();

            if (collider != null)
                DestroyImmediate(collider);
        }
    }
}