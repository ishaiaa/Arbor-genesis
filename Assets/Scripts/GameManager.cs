using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool isInputEnabled = true;
    
    [SerializeField]
    public ItemType[] itemTypes;
    public Quest[] questList;
    public Inventory inventory = new Inventory();
}
