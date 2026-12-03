using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Moose
{
    public class FacilityLightingEditor : EditorWindow
    {
        private int emergencyPercentage = 30;
        private int poweredPercentage = 50;
        private int brokenPercentage = 20;

        [MenuItem("Tools/Lighting Distribution")]
        public static void OpenWindow()
        {
            GetWindow<FacilityLightingEditor>("Facility Lighting");
        }

        private void OnGUI()
        {
            GUILayout.Label("Facility Lighting Distribution", EditorStyles.boldLabel);

            EditorGUILayout.Space();

            GameObject selectedObject = Selection.activeGameObject;

            if (selectedObject == null)
            {
                EditorGUILayout.HelpBox("Select a floor or room in the Hierarchy.", MessageType.Info);
                return;
            }

            FacilityLight[] lights = selectedObject.GetComponentsInChildren<FacilityLight>(true);

            EditorGUILayout.LabelField("Selected Object", selectedObject.name);
            EditorGUILayout.LabelField("Lights Found", lights.Length.ToString());

            EditorGUILayout.Space();

            emergencyPercentage = EditorGUILayout.IntSlider("Emergency (%)", emergencyPercentage, 0, 100);
            poweredPercentage = EditorGUILayout.IntSlider("Powered (%)", poweredPercentage, 0, 100);
            brokenPercentage = EditorGUILayout.IntSlider("Broken (%)", brokenPercentage, 0, 100);

            int total = emergencyPercentage + poweredPercentage + brokenPercentage;

            EditorGUILayout.LabelField("Total", total + "%");

            if (total != 100)
            {
                EditorGUILayout.HelpBox("Percentages must add up to 100%.", MessageType.Warning);
                return;
            }

            EditorGUILayout.Space();

            GUI.enabled = lights.Length > 0 && !Application.isPlaying && !EditorUtility.IsPersistent(selectedObject);

            if (GUILayout.Button("Apply Lighting Distribution", GUILayout.Height(30)))
            {
                ApplyDistribution(lights);
            }

            GUI.enabled = true;
        }

        private void ApplyDistribution(FacilityLight[] lights)
        {
            List<FacilityLight> shuffledLights = new List<FacilityLight>(lights);

            // Randomize the order of the selected fixtures.
            for (int i = shuffledLights.Count - 1; i > 0; i--)
            {
                int randomIndex = Random.Range(0, i + 1);

                FacilityLight temporary = shuffledLights[i];
                shuffledLights[i] = shuffledLights[randomIndex];
                shuffledLights[randomIndex] = temporary;
            }

            // Calculate how many fixtures should use each mode.
            int emergencyCount = Mathf.RoundToInt(lights.Length * emergencyPercentage / 100f);
            int poweredCount = Mathf.RoundToInt(lights.Length * poweredPercentage / 100f);

            poweredCount = Mathf.Min(poweredCount, lights.Length - emergencyCount);

            Undo.IncrementCurrentGroup();

            int undoGroup = Undo.GetCurrentGroup();

            Undo.SetCurrentGroupName("Apply Facility Lighting Distribution");

            for (int i = 0; i < shuffledLights.Count; i++)
            {
                FacilityLight light = shuffledLights[i];

                FacilityLight.LightMode mode;

                if (i < emergencyCount)
                    mode = FacilityLight.LightMode.Emergency;
                else if (i < emergencyCount + poweredCount)
                    mode = FacilityLight.LightMode.Powered;
                else
                    mode = FacilityLight.LightMode.Broken;

                // Modify the serialized light mode.
                SerializedObject serializedLight = new SerializedObject(light);
                SerializedProperty lightMode = serializedLight.FindProperty("lightMode");

                lightMode.enumValueIndex = (int)mode;

                serializedLight.ApplyModifiedProperties();

                // Preserve changes as prefab instance overrides.
                PrefabUtility.RecordPrefabInstancePropertyModifications(light);

                EditorSceneManager.MarkSceneDirty(light.gameObject.scene);
            }

            Undo.CollapseUndoOperations(undoGroup);

            Debug.Log($"Configured {lights.Length} lights: {emergencyCount} Emergency, {poweredCount} Powered, {lights.Length - emergencyCount - poweredCount} Broken.");
        }

        private void OnSelectionChange()
        {
            Repaint();
        }
    }
}