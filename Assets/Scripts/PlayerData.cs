using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public float volumeIsSet;

    public PlayerData (MainMenu mainMenu)
    {
        volumeIsSet = mainMenu.volumeIsSet;
    }
}
