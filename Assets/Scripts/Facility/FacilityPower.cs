using UnityEngine;
using System;

namespace Moose
{
    public class FacilityPower : MonoBehaviour
    {
        public static FacilityPower Instance { get; private set; }

        public bool HasPower { get; private set; }
        
        // Notifies subscribed components when facility power is restored.
        public event Action OnPowerRestored;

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

            // Notify all components that depend on facility power.
            OnPowerRestored?.Invoke();
        }
    }
}