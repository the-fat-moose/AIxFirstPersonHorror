using UnityEngine;

namespace Moose
{
    public class FacilityPower : MonoBehaviour
    {
        public static FacilityPower Instance { get; private set; }

        public bool HasPower { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void TurnOnPower()
        {
            if (HasPower)
                return;

            HasPower = true;

            Debug.Log("FACILITY POWER ON");
        }
    }
}