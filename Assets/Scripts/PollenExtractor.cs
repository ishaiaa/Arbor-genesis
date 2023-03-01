using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PollenExtractor : MonoBehaviour
{
    public InventoryDisplay interactionInventory;

    public void ClickInteract()
    {
        gameObject.GetComponent<InventoryInteraction>().StartInteraction(InteractionType.Extracting);
        gameObject.GetComponent<SoundEffects>().PlaySound(SoundInteractions.TableInteraction, 1.0f);
        interactionInventory.UpdateInventoryDisplay(Types.Plant);
        return;
    }

    public void ExtractGenotype(Item item)
    {
        GameManager gameManager = gameObject.GetComponent<GameManager>();

        gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.PollenExtract, 0.9f);

        int pollenID = -1;

        foreach (ItemType itemType in gameManager.itemTypes)
        {
            if (itemType.type == Types.Pollen && itemType.relatedTo == item.itemTypeReference)
            {
                pollenID = itemType.id;
                break;
            }
        }

        Item pollenItemReference = item.Clone();
        pollenItemReference.itemTypeReference = pollenID;
        pollenItemReference.description = "Py³ek pobrany w twojej pracowni";

        if (!gameManager.inventory.IsDuplicate(pollenItemReference))
        {
            gameManager.inventory.RemoveItem(item);
            gameManager.inventory.AddItem(pollenItemReference, gameManager.GetComponent<DayCycle>().dayNumber);
        }

        return;
    }
}
