using UnityEngine;

namespace Moose
{
    public class NoiseEvent
    {
        public Vector3 position;
        public float loudness;
        public float creationTime;

        public NoiseEvent(Vector3 position, float loudness)
        {
            this.position = position;
            this.loudness = loudness;

            // Record when the noise was generated.
            creationTime = Time.time;
        }
    }
}