using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public string ItemName;

    public string GetItemName()
    {
        return ItemName;
    }

    
    public void Interact()
    {
        if (!InventorySystem.Instance.CheckIfFull())
        {
            Debug.Log("Item " + ItemName + " added to inventory");
            InventorySystem.Instance.AddToInventory(ItemName);
            Destroy(gameObject);
        }
    }
}