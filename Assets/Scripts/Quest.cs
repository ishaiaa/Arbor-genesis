using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum QuestStatus
{
    Hidden,
    New,
    Active,
    Completed,
}

[System.Serializable]
public class Quest
{
    public string title;
    [TextArea(3, 10)]
    public string description;
    public Item[] startingItems;

    [TextArea(3, 10)]
    public string note;
    public QuestStatus status;

    public int startingDay;
    public int finishDay;

    public ItemCriteria[] questCriteria;

    [TextArea(3, 10)]
    public string rewardMessage;
    public int rewardMoney;
    public Item[] rewardItems;

    public void Activate(int day)
    {
        this.status = QuestStatus.Active;
        this.startingDay = day;
    }

    public void Complete(int day)
    {
        this.status = QuestStatus.Completed;
        this.finishDay = day;
    }
}
