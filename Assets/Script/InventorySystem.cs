using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class InventorySystem : MonoBehaviour
{
 
    public static InventorySystem Instance { get; set; }
 
    public List<GameObject> slotList = new List<GameObject>();
    public List<String> itemList = new List<String>();
    private GameObject itemToAdd;
    private GameObject whatSlotToEquip;
    
    public GameObject inventoryScreenUI;
    public GameObject inventoryPanel;
    public bool isOpen;
    public bool isFull;
 
 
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
        populateSlotList();
    }

    private void populateSlotList()
    {
        foreach (Transform item in inventoryPanel.transform)
        {
            if (item.CompareTag("Slot"))
            {
                slotList.Add(item.gameObject);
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

    public void AddToInventory(string itemName)
    {
        whatSlotToEquip = FindNextEmptySlot();
        itemToAdd = Instantiate(Resources.Load(itemName),whatSlotToEquip.transform.position,whatSlotToEquip.transform.rotation) as GameObject;
        itemToAdd.transform.SetParent(whatSlotToEquip.transform);
        itemList.Add(itemName);
        Debug.Log("item added to inventory");
    }

    public bool CheckIfFull()
    {
        foreach (var item in slotList)
        {
            if (item.transform.childCount == 0)
            {
                return false;
            }
        }
        return true;
    }

    private GameObject FindNextEmptySlot()
    {
        foreach (var item in slotList)
        {
            if (item.transform.childCount == 0)
            {
                return item;
            }
        }
        return new GameObject();
    }
}
