using System.Collections.Generic;
using UnityEngine;

namespace Moose
{
    public class PlayerInventory : MonoBehaviour
    {
        private HashSet<string> items = new HashSet<string>();

        public void AddItem(string itemID)
        {
            if (items.Add(itemID))
            {
                Debug.Log("Picked up: " + itemID);
            }
        }

        public bool HasItem(string itemID)
        {
            return items.Contains(itemID);
        }
    }
}