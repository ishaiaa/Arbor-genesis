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
}
