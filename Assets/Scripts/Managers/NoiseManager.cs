using UnityEngine;

namespace Moose
{
    public class NoiseManager : MonoBehaviour
    {
        public static NoiseManager Instance { get; private set; }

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
            return latestNoise;
        }
    }
}