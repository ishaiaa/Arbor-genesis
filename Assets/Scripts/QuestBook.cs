using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestBook : MonoBehaviour
{
    public GameManager gameManager;

    public GameObject leftArrow;
    public GameObject rightArrow;

    public Text questNumber;
    int questNumberValue = 1;
    int maxQuests;

    void UpdateArrows()
    {
        leftArrow.SetActive(questNumberValue > 1);
        rightArrow.SetActive(questNumberValue < maxQuests);
    }

    public void TogglePage(int direction)
    {
        if (questNumberValue + direction >= 1 && questNumberValue + direction <= maxQuests)
        {
            questNumberValue += direction;
            UpdateArrows();
            questNumber.text = "Zadanie " + questNumberValue;
        }
    }

    void Start()
    {
        maxQuests = gameManager.questList.Length;
        UpdateArrows();
    }

    void Update()
    {
        
    }
}
