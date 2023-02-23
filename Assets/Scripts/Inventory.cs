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

    public void RemoveItem(Item itemReference)
    {
        Debug.Log("Not implemented");
    }
}
