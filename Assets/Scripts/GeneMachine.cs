using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneMachine : MonoBehaviour
{
    public InventoryDisplay interactionInventory;

    public void ClickInteract()
    {
        gameObject.GetComponent<InventoryInteraction>().StartInteraction(InteractionType.Researching);
        gameObject.GetComponent<SoundEffects>().PlaySound(SoundInteractions.MachineOpen, 1.0f);

        interactionInventory.UpdateInventoryDisplay(Types.Plant, -2);
        return;
    }

    public void ResearchGenotype(Item item)
    {
        GameManager gameManager = gameObject.GetComponent<GameManager>();
        int randomChance = Random.Range(0, 3);

        if (randomChance == 0)
        {
            gameManager.inventory.RemoveItem(item);
            gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.MachineError, 0.5f);

            Debug.Log("ITEM DESTROYED !!!!!");
            return;
        }

        int flowerID = item.itemTypeReference;
        int seedID = gameManager.itemTypes[flowerID].relatedTo;
        int pollenID = -1;

        foreach(ItemType itemType in gameManager.itemTypes)
        {
            if(itemType.relatedTo == flowerID)
            {
                pollenID = itemType.id;
                break;
            }
        }

        Item seedItemReference = item.Clone();
        seedItemReference.itemTypeReference = seedID;

        Item pollenItemReference = item.Clone();
        pollenItemReference.itemTypeReference = pollenID;

        item.isGenotypeVisible = true;

        gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.MachineSuccess, 0.5f);

        foreach (Item inventoryItem in gameManager.inventory.items)
        {
            if (inventoryItem.EqualsNoDescription(item))
            {
                inventoryItem.isGenotypeVisible = true;
                continue;
            }
            if (inventoryItem.EqualsNoDescription(seedItemReference))
            {
                inventoryItem.isGenotypeVisible = true;
                continue;
            }
            if (inventoryItem.EqualsNoDescription(pollenItemReference))
            {
                inventoryItem.isGenotypeVisible = true;
                continue;
            }
        }
    }
}
