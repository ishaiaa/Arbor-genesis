using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum IncubatorState
{
    Empty,
    Sprouting,
    Grown,
    Seeded,
    Dead,
};

public class Incubator : MonoBehaviour
{
    public Image flowerDisplay;
    public Sprite emptySprite;
    public GameManager gameManager;
    IncubatorsManager incubatorsManager;

    public int incubatorID;

    public IncubatorState currentState;

    ItemType[] itemTypes;

    public Item currentItem = null;
    public Item pollenItem = null;

    void Start()
    {
        currentState = IncubatorState.Empty;
        itemTypes = gameManager.itemTypes;
        incubatorsManager = gameManager.GetComponent<IncubatorsManager>();
        UpdateSprite();
    }

    public void Click(BaseEventData eventData)
    {
        PointerEventData ped = (PointerEventData)eventData;
        
        if (ped.pointerId == -1)
        {
            incubatorsManager.OnIncubatorLeftClick(incubatorID);
            return;
        }
        incubatorsManager.OnIncubatorRightClick(incubatorID);
    }

    public void UpdateSprite()
    {
        if(currentState == IncubatorState.Empty || currentItem == null)
        {
            flowerDisplay.sprite = emptySprite;
            return;
        }

        if(currentState == IncubatorState.Sprouting)
        {
            flowerDisplay.sprite = itemTypes[currentItem.itemTypeReference].sprites.alternateSprites[0];
            return;
        }

        if(currentState == IncubatorState.Dead)
        {
            flowerDisplay.sprite = itemTypes[currentItem.itemTypeReference].sprites.alternateSprites[2];
            return;
        }

        flowerDisplay.sprite = DetermineSprite(currentItem, itemTypes[currentItem.itemTypeReference]);
    }

    public Sprite DetermineSprite(Item item, ItemType itemType)
    {
        if (itemType.type != Types.Plant)
        {
            return itemType.sprites.defaultSprite;
        }
        Genotype itemColor = item.GetGenotypeData(Genes.Color);
        if (itemColor.allels.GetID() == 0)
        {
            return itemType.sprites.alternateSprites[1];
        }
        return itemType.sprites.defaultSprite;
    }

    public void ToggleNextPhase()
    {
        if(currentState == IncubatorState.Sprouting)
        {
            currentState = IncubatorState.Grown;
            UpdateSprite();
            return;
        }

        if (currentState == IncubatorState.Seeded)
        {
            currentState = IncubatorState.Dead;
            UpdateSprite();
            return;
        }
    }

    public void Plant(Item item)
    {
        if (currentState != IncubatorState.Empty) return;

        if (itemTypes[item.itemTypeReference].type != Types.Seeds) return;

        int plantReference = itemTypes[item.itemTypeReference].relatedTo;

        Item plant = item.Clone();
        plant.itemTypeReference = plantReference;
        plant.description = "Roœlina wychodowana w inkubatorze";
        plant.recievedOnDay = gameManager.GetComponent<DayCycle>().dayNumber;

        gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.Plant, 1.0f);

        currentItem = plant;
        currentState = IncubatorState.Sprouting;

        UpdateSprite();
    }

    public void Seed(Item item)
    {
        if (currentState != IncubatorState.Grown) return;

        if (itemTypes[item.itemTypeReference].type != Types.Pollen) return;

        int plantReference = itemTypes[item.itemTypeReference].relatedTo;

        if (plantReference != currentItem.itemTypeReference) return;

        gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.Plant, 1.0f);

        pollenItem = item;

        currentState = IncubatorState.Seeded;

        UpdateSprite();
    }

    public void Harvest()
    {
        Debug.Log("Harvest Called");
        Debug.Log(currentState);

        if (currentState == IncubatorState.Grown)
        {
            Debug.Log("???");
            int dayRecieved = gameManager.GetComponent<DayCycle>().dayNumber;
            Debug.Log("HÊ?");

            Debug.Log(gameManager.inventory.IsDuplicate(currentItem));

            gameManager.inventory.AddItem(currentItem, dayRecieved);

            currentItem = null;
            currentState = IncubatorState.Empty;
            gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.Harvest, 1.0f);

            UpdateSprite();

        }

        if (currentState == IncubatorState.Dead)
        {
            int dayRecieved = gameManager.GetComponent<DayCycle>().dayNumber;

            currentItem.description = "Nasiona roœliny wychodowanej w inkubatorze";
            currentItem.itemTypeReference = itemTypes[currentItem.itemTypeReference].relatedTo;

            currentItem = currentItem.CrossGenotypes(pollenItem);

            if (!gameManager.inventory.IsDuplicate(currentItem))
            {
                currentItem.isGenotypeVisible = false;
                gameManager.inventory.AddItem(currentItem, dayRecieved);
            }

            currentItem = null;
            currentState = IncubatorState.Empty;
            gameManager.GetComponent<SoundEffects>().PlaySound(SoundInteractions.SeedHarvest, 1.0f);

            UpdateSprite();
        }
    }
}