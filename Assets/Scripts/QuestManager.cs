using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public GameManager gameManager;
    public DayCycle dayCycle;
    public QuestBook questBook;
    public InventoryDisplay inventoryDisplay;

    public int activeQuest = -1;

    void ActivateQuest(int questID)
    {
        activeQuest = questID;
        Quest selectedQuest = gameManager.questList[questID-1];

        selectedQuest.Activate(dayCycle.dayNumber);

        foreach(Item item in selectedQuest.startingItems)
        {
            gameManager.inventory.AddItem(item, dayCycle.dayNumber);
        }
        questBook.UpdatePageContent(activeQuest);
        inventoryDisplay.UpdateInventoryDisplay();
    }

    void CompleteQuest(int questID)
    {
        Quest selectedQuest = gameManager.questList[questID - 1];

        selectedQuest.Complete(dayCycle.dayNumber);

        foreach (Item item in selectedQuest.rewardItems)
        {
            gameManager.inventory.AddItem(item, dayCycle.dayNumber);
        }

        inventoryDisplay.UpdateInventoryDisplay();
    }

    public void ClickInteract()
    {
        Debug.Log("QUEST CLICK" + activeQuest);
        if(activeQuest == -1)
        {
            Debug.Log("QUEST SIE ROZPOCZYNA");
            int ids = 1;
            foreach (Quest quest in gameManager.questList)
            {
                if(quest.status == QuestStatus.New)
                {
                    ActivateQuest(ids);
                    return;
                }
                ids++;
            }
            return;
        }
        VerifyQuest();
    }

    public void VerifyQuest()
    {
        bool result = VerifyItemsCriteria();
        if (result)
        {
            CompleteQuest(activeQuest);
            questBook.UpdatePageContent(activeQuest);
            UnlockQuest(activeQuest + 1);
            activeQuest = -1;
        }
    }

    void UnlockQuest(int number)
    {
        if (number > gameManager.questList.Length) return;
        Quest selectedQuest = gameManager.questList[number - 1];
        selectedQuest.status = QuestStatus.New;
        questBook.UpdateQuestCount();
    }

    void StartNextQuest()
    {
        if(activeQuest < gameManager.questList.Length)
        {
            ActivateQuest(activeQuest + 1);
        }
    }

    bool VerifyItemsCriteria()
    {
        Quest selectedQuest = gameManager.questList[activeQuest - 1];

        bool isCriteriaMet = true;

        foreach (ItemCriteria itemCriteria in selectedQuest.questCriteria)
        {
            bool doAnyItemMatch = false;
            for (int i = gameManager.inventory.items.Count - 1; i >= 0; i--)
            {
                Item inventoryItem = gameManager.inventory.items[i];
                if (itemCriteria.itemTypeReference != inventoryItem.itemTypeReference) continue;

                bool doAllGenesMatch = true;

                foreach (GeneCriteria geneCriteria in itemCriteria.geneCriterias)
                {
                    Genotype genotype = inventoryItem.GetGenotypeData(geneCriteria.targetGene);
                    if (genotype == null)
                    {
                        doAllGenesMatch = false;
                        break;
                    }


                    if (geneCriteria.IsCompatabile(genotype.allels)) continue;
                }

                if (doAllGenesMatch)
                {
                    doAnyItemMatch = true;
                    break;
                }
            }
            if (!doAnyItemMatch) return false;
        }

        return isCriteriaMet;
    }
}
