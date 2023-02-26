using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Inventory
{
    public List<Item> items;

    public Inventory(Item[] itemList)
    {
        foreach (Item item in itemList)
        {
            items.Add(item);
        }
    }

    public Inventory()
    {
        items = new List<Item>();
    }

    public void AddItem(Item item, int day)
    {
        item.recievedOnDay = day;
        items.Add(item);
    }

    public bool IsDuplicate(Item item)
    {
        foreach(Item inventoryItem in items)
        {
            if (inventoryItem.Equals(item)) return true;
        }
        return false;
    }

    public void RemoveItem(Item itemReference)
    {
        foreach(Item itemslot in items)
        {
            if (itemReference.Equals(itemslot))
            {
                items.Remove(itemslot);
                return;
            }
        }
    }
}
