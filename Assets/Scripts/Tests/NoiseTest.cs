using UnityEngine;

namespace Moose
{
    public class NoiseTest : MonoBehaviour
    {
        [SerializeField] private float loudness = 1f;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                NoiseManager.Instance.CreateNoise(transform.position, loudness);

                Debug.Log("Noise created!");
            }
        }
    }
}