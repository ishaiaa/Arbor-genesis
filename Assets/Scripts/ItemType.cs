using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum Types
{
    Plant,
    Seeds,
    Pollen,
    Generic
}

[System.Serializable]
public class ItemType
{
    public int id;
    public string name;
    public string displayName;
    public Types type;
    public ConditionalSprites sprites;
    public int relatedTo;
}
