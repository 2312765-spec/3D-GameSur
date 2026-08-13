using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{

    public static InventorySystem Instance { get; set; }

    public GameObject inventoryScreenUI;
    public bool isOpen;
    public List<GameObject> slotlist = new List<GameObject>();
    public List<string> itemlist = new List<string>();
    private GameObject itemtoAdd;
    private GameObject whatSlotToEquip;
    //public bool isFull;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }


    void Start()
    {
        
        isOpen = false;

        PopulateSlotList();
    }
    private void PopulateSlotList()
    {
        foreach(Transform child in inventoryScreenUI.transform)
        {
            if (child.CompareTag("Slot"))
            {
                slotlist.Add(child.gameObject);
            }
        }
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.I) && !isOpen)
        {

            Debug.Log("i is pressed");
            inventoryScreenUI.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            isOpen = true;

        }
        else if (Input.GetKeyDown(KeyCode.I) && isOpen)
        {
            inventoryScreenUI.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            isOpen = false;
        }
    }
    public void AddToInventory(string itemname)
    {
        
        
           
            Debug.Log("The inventory is full");
    
        
            whatSlotToEquip = FindNextEmptySlot();
            itemtoAdd = Instantiate(Resources.Load<GameObject>(itemname)
                ,whatSlotToEquip.transform.position,whatSlotToEquip.transform.rotation);
        itemtoAdd.transform.SetParent(whatSlotToEquip.transform);
            itemlist.Add(itemname);
            
        
    }
    private GameObject FindNextEmptySlot()
    {
        foreach(GameObject slot in slotlist)
        {
            if(slot.transform.childCount == 0)
            {
                return slot;
            }
            
        }
        return new GameObject();
    }
    public bool CheckIfFull()
    {
        int counter = 0;
        foreach(GameObject slot in slotlist)
        {
            if(slot.transform.childCount > 0)
            {
                counter += 1;
            }
            
        }
        if (counter == 28)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}