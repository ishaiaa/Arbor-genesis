using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public GameObject icon;
    public Item itemData;
    public ItemType itemType;
    public InventoryDescription displayReference;

    void Start()
    {
        icon.GetComponent<Image>().sprite = itemType.sprites.defaultSprite;
        HideDescription();
    }
    
    public void Prprp()
    {
        Debug.Log("PRPRPR");
    }

    public void ShowDescription()
    {
        displayReference.DisplayItemInfo(itemData, itemType);
        gameObject.GetComponent<Image>().color = new Color(0, 0, 0, 0.9f);
        icon.GetComponent<Image>().color = new Color(1.0f, 1.0f, 1.0f, 0.9f);
    }

    public void HideDescription()
    {
        displayReference.ClearDescription();
        gameObject.GetComponent<Image>().color = new Color(0, 0, 0, 0.2f);
        icon.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f, 0.2f);
    }
}
