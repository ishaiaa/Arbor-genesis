using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDisplay : MonoBehaviour
{
    Inventory playerInventory;
    ItemType[] itemTypes;

    public GameManager gameManager;
    public GameObject inventorySlot;
    public GameObject inventoryGUI;
    public InventoryDescription inventoryDescription;

    public void DisplayInventory()
    {
        foreach(Item item in playerInventory.items)
        {
            GameObject newSlot = Instantiate(inventorySlot);
            InventorySlot slotConfig = newSlot.GetComponent<InventorySlot>();
            
            slotConfig.itemData = item;
            slotConfig.itemType = itemTypes[item.itemTypeReference];
            slotConfig.displayReference = inventoryDescription;
            
            newSlot.transform.parent = inventoryGUI.transform;

            RectTransform rectTransform = newSlot.GetComponent<RectTransform>();
            rectTransform.localScale = new Vector2(1, 1);
            Vector3 test = rectTransform.localPosition;
            test.z = 0;
            rectTransform.localPosition = test;
        }
    }
    
    void Start()
    {
        itemTypes = gameManager.itemTypes;
        playerInventory = gameManager.inventory;

        DisplayInventory();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
