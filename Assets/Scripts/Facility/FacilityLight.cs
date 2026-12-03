using UnityEngine;

namespace Moose
{
    public class FacilityLight : MonoBehaviour
    {
        public enum LightMode
        {
            Emergency,
            Powered,
            Broken
        }

        [Header("Light Settings")]
        [SerializeField] private LightMode lightMode = LightMode.Powered;
        [SerializeField] private Light pointLight;

        [Range(0f, 1f)]
        [SerializeField] private float emergencyIntensityMultiplier = 0.35f;

        [Header("Panel Materials")]
        [SerializeField] private Renderer[] emissiveRenderers;
        [SerializeField] private Material poweredMaterial;
        [SerializeField] private Material emergencyMaterial;
        [SerializeField] private Material unpoweredMaterial;

        private float originalIntensity;
        private FacilityPower facilityPower;

        private void Start()
        {
            // Preserve the original intensity configured on the prefab.
            if (pointLight != null)
                originalIntensity = pointLight.intensity;

            facilityPower = FacilityPower.Instance;

            // Listen for the generator restoring facility power.
            if (facilityPower != null)
                facilityPower.OnPowerRestored += UpdateLighting;

            UpdateLighting();
        }

        private void UpdateLighting()
        {
            bool hasPower = facilityPower != null && facilityPower.HasPower;

            switch (lightMode)
            {
                case LightMode.Emergency:
                    SetLighting(true, emergencyIntensityMultiplier, emergencyMaterial);
                    break;

                case LightMode.Powered:
                    SetLighting(hasPower, 1f, hasPower ? poweredMaterial : unpoweredMaterial);
                    break;

                case LightMode.Broken:
                    SetLighting(false, 0f, unpoweredMaterial);
                    break;
            }
        }

        private void SetLighting(bool lightEnabled, float intensityMultiplier, Material panelMaterial)
        {
            // Control the actual illumination.
            if (pointLight != null)
            {
                pointLight.enabled = lightEnabled;
                pointLight.intensity = originalIntensity * intensityMultiplier;
            }

            // Update the appearance of each fluorescent panel or bar.
            foreach (Renderer panel in emissiveRenderers)
            {
                if (panel != null && panelMaterial != null)
                    panel.sharedMaterial = panelMaterial;
            }
        }

        private void OnDestroy()
        {
            if (facilityPower != null)
                facilityPower.OnPowerRestored -= UpdateLighting;
        }
    }
}