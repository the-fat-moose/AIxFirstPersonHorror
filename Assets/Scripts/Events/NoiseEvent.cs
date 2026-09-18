using UnityEngine;

namespace Moose
{
    public class NoiseEvent
    {
        public Vector3 position;
        public float loudness;

        public NoiseEvent(Vector3 position, float loudness)
        {
            this.position = position;
            this.loudness = loudness;
        }
    }
}