using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;



public class InventoryDisplay : MonoBehaviour
{
    public Inventory playerInventory;
    ItemType[] itemTypes;

    public GameManager gameManager;
    public GameObject inventorySlot;
    public GameObject inventoryGUI;
    public InventoryDescription inventoryDescription;
    public InventoryInteraction inventoryInteraction;

    
    public void UpdateInventoryDisplay(Types filterItems = Types.Generic, int typeReference = -1)
    {
        foreach (Transform child in inventoryGUI.transform) {
            Destroy(child.gameObject);
        }

        foreach (Item item in playerInventory.items)
        {
            if(filterItems != Types.Generic && filterItems != itemTypes[item.itemTypeReference].type)
            {
                continue;
            }
            if(typeReference >= 0 && itemTypes[item.itemTypeReference].relatedTo != typeReference)
            {
                continue;
            }
            if(typeReference == -2 && item.isGenotypeVisible)
            {
                continue;
            }

            GameObject newSlot = Instantiate(inventorySlot);
            InventorySlot slotConfig = newSlot.GetComponent<InventorySlot>();
            
            slotConfig.itemData = item;
            slotConfig.itemType = itemTypes[item.itemTypeReference];
            slotConfig.displayReference = inventoryDescription;
            slotConfig.inventoryInteractionReference = inventoryInteraction;

            newSlot.transform.parent = inventoryGUI.transform;

            RectTransform rectTransform = newSlot.GetComponent<RectTransform>();
            rectTransform.localScale = new Vector2(1, 1);
            Vector3 localPos = rectTransform.localPosition;
            localPos.z = 0;
            rectTransform.localPosition = localPos;
        }
    }

    

    void Start()
    {
        itemTypes = gameManager.itemTypes;
        playerInventory = gameManager.inventory;
        

        UpdateInventoryDisplay();
    }

    // Update is called once per frame
    
}
