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
    public string description;
    public Item[] startingItems;

    public QuestStatus status;
    public ItemCriteria[] questCriteria;

    public string rewardMessage;
    public int rewardMoney;
    public Item[] rewardItems;
}
