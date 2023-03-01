using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class IncubatorsManager : MonoBehaviour
{
    public Incubator[] incubators;
    public InventoryDisplay interactionInventory;
    public InventoryInteraction inventoryInteraction;
    public int selectedIncubator = -1;

    private void Start()
    {
        GameManager gameManager = inventoryInteraction.GetComponent<GameManager>();

        if (gameManager.saveData == null) return;

        int incubatorID = 0;

        foreach(Incubator inc in incubators)
        {
            IncubatorSaveState iss = gameManager.saveData.incubatorsData[incubatorID];
            inc.currentItem = iss.currentItem;
            inc.pollenItem = iss.pollenItem;
            inc.currentState = iss.currentState;

            inc.UpdateSprite();

            incubatorID++;
        }
    }

    public void OnIncubatorLeftClick(int incubatorID)
    {
        selectedIncubator = incubatorID;
        if(incubators[incubatorID].currentState == IncubatorState.Empty)
        {
            inventoryInteraction.StartInteraction(InteractionType.Planting);
            interactionInventory.UpdateInventoryDisplay(Types.Seeds);
            return;
        }
        if (incubators[incubatorID].currentState == IncubatorState.Grown)
        {
            inventoryInteraction.StartInteraction(InteractionType.Seeding);
            interactionInventory.UpdateInventoryDisplay(Types.Pollen, incubators[incubatorID].currentItem.itemTypeReference);
            return;
        }
    }

    public void SleepGrow()
    {
        foreach(Incubator incubator in incubators)
        {
            incubator.ToggleNextPhase();
        }
    }

    public void OnIncubatorRightClick(int incubatorID)
    {
        Debug.Log(incubators[incubatorID].currentState);

        selectedIncubator = incubatorID;
        if (incubators[incubatorID].currentState == IncubatorState.Grown)
        {
            incubators[incubatorID].Harvest();
            return;
        }
        if (incubators[incubatorID].currentState == IncubatorState.Dead)
        {
            incubators[incubatorID].Harvest();
            return;
        }
    }

    public void Plant(Item item)
    {
        if (selectedIncubator == -1) return;
        incubators[selectedIncubator].Plant(item);
    }

    public void Seed(Item item)
    {
        if (selectedIncubator == -1) return;
        incubators[selectedIncubator].Seed(item);
    }
}
