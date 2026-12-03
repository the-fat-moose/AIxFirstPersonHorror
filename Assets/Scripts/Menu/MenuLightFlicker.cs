using System.Collections;
using UnityEngine;

namespace Moose
{
    [RequireComponent(typeof(Light))]
    public class MenuLightFlicker : MonoBehaviour
    {
        [Header("Flicker Interval")]
        [SerializeField] private float minInterval = 4f;
        [SerializeField] private float maxInterval = 10f;

        [Header("Flicker Duration")]
        [SerializeField] private float minDuration = 0.08f;
        [SerializeField] private float maxDuration = 0.2f;

        [Header("Flicker Intensity")]
        [Range(0f, 1f)]
        [SerializeField] private float dimMultiplier = 0.1f;

        private Light faceLight;
        private float originalIntensity;

        private void Awake()
        {
            faceLight = GetComponent<Light>();
            originalIntensity = faceLight.intensity;
        }

        private void OnEnable()
        {
            StartCoroutine(FlickerRoutine());
        }

        private IEnumerator FlickerRoutine()
        {
            while (true)
            {
                // Wait a random amount of time before flickering.
                yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

                // Briefly dim the Warden's face light.
                faceLight.intensity = originalIntensity * dimMultiplier;

                yield return new WaitForSeconds(Random.Range(minDuration, maxDuration));

                // Restore the original lighting.
                faceLight.intensity = originalIntensity;
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();

            // Restore the original intensity.
            if (faceLight != null)
                faceLight.intensity = originalIntensity;
        }
    }
}