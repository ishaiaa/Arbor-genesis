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
    public Text questDescription;
    public Text questDetails;

    public Button button;
    public Sprite activeSprite;
    public Sprite inactiveSprite;

    int questNumberValue = 1;
    int maxQuests = 0;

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
            gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.PageTurn, 0.5f);
            UpdatePageContent(questNumberValue);
        }
    }

    public void UpdatePageContent(int page)
    {
        UpdateQuestCount();

        //Description
        Quest questData = gameManager.questList[page - 1];
        questNumber.text = string.Format("{0}. {1}", page, questData.title);

        string finishText = questData.status == QuestStatus.Completed ? "\nPodsumowanie:\n" + questData.rewardMessage : ""; 

        questDescription.text = string.Format("{0}\n{1}", questData.description, finishText);


        //Details
        string startDay = questData.startingDay > 0 ? ""+questData.startingDay : "-";
        string endDay =   questData.finishDay   > 0 ? ""+questData.finishDay : "-";

        string startItems = "";

        foreach(Item item in questData.startingItems)
        {
            string type = gameManager.itemTypes[item.itemTypeReference].displayName;
            string genotypeInfo = item.isGenotypeVisible ? "genotyp odkryty" : "genotyp nieznany";
            startItems += string.Format("\n- {0}, {1}", type, genotypeInfo);
        }

        string endItems = "";

        foreach (ItemCriteria item in questData.questCriteria)
        {
            string type = gameManager.itemTypes[item.itemTypeReference].displayName;
            string genotypeInfo = item.geneCriterias.Length > 0 ? "okreœlony genotyp" : "dowolny genotyp";
            endItems += string.Format("\n- {0}, {1}", type, genotypeInfo);
        }

        string note = questData.note.Length > 0 ? "Notka:\n" + questData.note : "";

        string detailsText = string.Format("Dzieñ rozpoczêcia: {0}\nDzieñ zakoñczenia: {1}\n\nPrzedmioty pocz¹tkowe: {2}\n\nPorz¹dany rezultat: {3}\n\n{4}",
            startDay, endDay, startItems, endItems, note);

        questDetails.text = detailsText;

        //Complete Button
        button.GetComponent<Image>().sprite = questData.status != QuestStatus.Completed ? activeSprite : inactiveSprite;

        string resultText = questData.status == QuestStatus.Active ? "Zakoñcz zadanie" : "Niedostêpny";
        resultText = questData.status == QuestStatus.Completed ? "Ukoñczony" : resultText;
        resultText = questData.status == QuestStatus.New ? "Rozpocznij" : resultText;
        button.GetComponentInChildren<Text>().text = resultText;
        button.enabled = questData.status != QuestStatus.Completed;
    }

    public void UpdateQuestCount()
    {
        maxQuests = 0;
        foreach (Quest quest in gameManager.questList)
        {
            if (quest.status == QuestStatus.Hidden) continue;
            maxQuests++;
        }


        UpdateArrows();
    }

    void Start()
    {
        UpdatePageContent(1);
    }

    void Update()
    {
        
    }
}
