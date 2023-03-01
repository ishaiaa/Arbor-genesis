using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum InteractionType
{
    Idle,
    Planting,
    Seeding,
    Researching,
    Extracting
} 

public class InventoryInteraction : MonoBehaviour
{
    public GameManager gameManager;
    public PanelsScaler panelsScaler;

    public IncubatorsManager incubatorsManager;
    public GeneMachine geneMachine;
    public PollenExtractor pollenExtractor;

    public InventoryToggle inventoryToggle;

    public bool isInteracting = false;
    public InteractionType currentInteraction = InteractionType.Idle;

    public void InventorySlotClick(GameObject eventTrigger)
    {
        Debug.Log("Click " + isInteracting);

        gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.ItemSelect, 1.0f);

        if (!isInteracting) return;


        InventorySlot itemSlot = eventTrigger.GetComponent<InventorySlot>();
        Item item = itemSlot.itemData;

        string itemName = gameManager.itemTypes[item.itemTypeReference].displayName;
        string room = panelsScaler.roomsNames[panelsScaler.selectedRoom];

        if(currentInteraction == InteractionType.Planting)
        {
            incubatorsManager.Plant(item);
        }

        if (currentInteraction == InteractionType.Seeding)
        {
            incubatorsManager.Seed(item);
        }

        if (currentInteraction == InteractionType.Researching)
        {
            geneMachine.ResearchGenotype(item);
        }

        if (currentInteraction == InteractionType.Extracting)
        {
            pollenExtractor.ExtractGenotype(item);
        }

        inventoryToggle.ToggleInventory(false);
    }

    public void StartInteraction(InteractionType interactionType)
    {
        if (interactionType == InteractionType.Idle) return;
        currentInteraction = interactionType;

        isInteracting = true;
        inventoryToggle.ToggleInventory(true);

    }

    public void CancelInteraction()
    {
        isInteracting = false;
        currentInteraction = InteractionType.Idle;
        inventoryToggle.ToggleInventory(false);

        incubatorsManager.selectedIncubator = -1;
    }

    public void CancelInteractionOnly()
    {
        isInteracting = false;
        currentInteraction = InteractionType.Idle;
    }
}
