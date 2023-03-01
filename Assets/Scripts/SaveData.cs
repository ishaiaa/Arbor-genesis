using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncubatorSaveState
{
    public int incubatorID;
    public IncubatorState currentState;
    public Item currentItem;
    public Item pollenItem;

    public IncubatorSaveState(int id, IncubatorState state, Item current, Item pollen)
    {
        this.incubatorID = id;
        this.currentState = state;
        this.currentItem = current;
        this.pollenItem = pollen;
    }

    public IncubatorSaveState(Incubator incubatorData)
    {
        this.incubatorID = incubatorData.incubatorID;
        this.currentState = incubatorData.currentState;
        this.currentItem = incubatorData.currentItem;
        this.pollenItem = incubatorData.pollenItem;
    }

    public IncubatorSaveState() { }
}

public class QuestSaveData
{
    public QuestStatus status;
    public int startingDay;
    public int finishDay;

    public QuestSaveData(QuestStatus qStatus, int start, int finish)
    {
        this.status = qStatus;
        this.startingDay = start;
        this.finishDay = finish;
    }

    public QuestSaveData() { }

    public QuestSaveData(Quest quest)
    {
        this.status = quest.status;
        this.startingDay = quest.startingDay;
        this.finishDay = quest.finishDay;
    }
}


public class SaveData
{
    public int dayNumber;
    public Item[] itemlist;
    public QuestSaveData[] questList;
    public IncubatorSaveState[] incubatorsData;

    public SaveData(int day, Item[] inv, QuestSaveData[] quests, IncubatorSaveState[] incubators)
    {
        this.dayNumber = day;
        this.itemlist = inv;
        this.questList = quests;
        this.incubatorsData = incubators;
    }

    public SaveData() { }

    public SaveData(GameManager gameManager)
    {
        this.dayNumber = gameManager.GetComponent<DayCycle>().dayNumber;
        this.itemlist = gameManager.inventory.items.ToArray();

        List<QuestSaveData> temp = new List<QuestSaveData>();
        foreach(Quest q in gameManager.questList)
        {
            temp.Add(new QuestSaveData(q));
        }

        this.questList = temp.ToArray();

        List<IncubatorSaveState> incTemp = new List<IncubatorSaveState>();
        foreach (Incubator inc in gameManager.GetComponent<IncubatorsManager>().incubators)
        {
            incTemp.Add(new IncubatorSaveState(inc));
        }

        this.incubatorsData = incTemp.ToArray();
    }
}
