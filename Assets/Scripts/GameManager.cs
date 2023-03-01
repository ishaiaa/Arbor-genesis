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
    public SaveData saveData;

    public void TryToSaveGame()
    {
        SaveData save = new SaveData(this);
        SaveSystem.SaveGameState(save);
    }

    public void TryToLoadGame()
    {
        saveData = SaveSystem.LoadGameState();
        if (saveData == null) return;

        gameObject.GetComponent<DayCycle>().dayNumber = saveData.dayNumber;
        inventory.items.Clear();
        inventory.items.AddRange(saveData.itemlist);

        int questID = 0;

        foreach(Quest quest in questList)
        {
            QuestSaveData qsd = saveData.questList[questID];

            quest.status = qsd.status;
            quest.startingDay = qsd.startingDay;
            quest.finishDay = qsd.finishDay;

            questID++;
        }

        gameObject.GetComponent<QuestManager>().DetermineActiveQuest();
    }

    private void Start()
    {
        try
        {
            SettingsConf configuration = GameObject.Find("SettingsConf").GetComponent<SettingsConf>() ?? null;
            if (configuration != null)
            {
                gameObject.GetComponent<AudioSource>().volume = configuration.sfxVolume;
            }
        }
        catch 
        {
            gameObject.GetComponent<AudioSource>().volume = 1.0f;

        }

        TryToLoadGame();
        gameObject.GetComponent<DayCycle>().AnnounceDay();
    }
}
