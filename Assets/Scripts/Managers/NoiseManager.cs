using UnityEngine;

namespace Moose
{
    public class NoiseManager : MonoBehaviour
    {
        public static NoiseManager Instance { get; private set; }

        [Header("Noise Settings")]
        [SerializeField] private float noiseLifetime = 0.5f;

        private NoiseEvent latestNoise;

        private void Awake()
        {
            Instance = this;
        }

        public void CreateNoise(Vector3 position, float loudness)
        {
            latestNoise = new NoiseEvent(position, loudness);
        }

        public NoiseEvent GetLatestNoise()
        {
            if (latestNoise == null)
                return null;

            // Discard expired noise events.
            if (Time.time - latestNoise.creationTime >= noiseLifetime)
            {
                latestNoise = null;
                return null;
            }

            return latestNoise;
        }
    }
}