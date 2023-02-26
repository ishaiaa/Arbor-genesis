using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDescription : MonoBehaviour
{
    public Text title;
    public Text description;
    public Text stats;

    public Image icon;
    public Sprite defaultIcon;

    private Dictionary<Genes, string> geneNameLookup = new Dictionary<Genes, string>()
    {
        {Genes.Color,   "Kolor" },
        {Genes.Edible,  "Jadalny" },
        {Genes.Healthy, "Zdrowy" },
        {Genes.Size,    "Rozmiar" },
    };
    
    public void ClearDescription()
    {
        UpdateTitle("");
        UpdateBottomText("");
        icon.sprite = defaultIcon;
        stats.text = "";
    }

    public void DisplayItemInfo(Item item, ItemType itemType)
    {
        UpdateTitle(itemType.displayName);
        UpdateBottomText(item.description);
        UpdateSprite(DetermineSprite(item, itemType));
        UpdateStats(itemType.type, item.recievedOnDay, item.isGenotypeVisible, item.itemGenotype);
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

    public void UpdateTitle(string titleText)
    {
        title.text = titleText;
    }

    public void UpdateBottomText(string descriptionText)
    {
        description.text = descriptionText;
    }

    public void UpdateSprite(Sprite displayIcon)
    {
        icon.sprite = displayIcon;
    }

    public void UpdateStats(Types type, int dayRecievedData, bool isGenotypeVisible, Genotype[] genotype)
    {
        string typeText = type == Types.Plant  ? "Roœlina" : "Nasiona";
               typeText = type == Types.Pollen ? "Py³ek" : typeText;

        string dayRecieved = "Pozyskano dnia " + dayRecievedData;
        string genotypeText = "Nieznany";
        if (isGenotypeVisible)
        {
            genotypeText = "";
            foreach(Genotype genes in genotype)
            {
                genotypeText += string.Format("\n- {0}: {1}", geneNameLookup[genes.gene], genes.allels.GetName());
            }

        }
        string finalText = string.Format("{0}\nTyp: {1}\nGenotyp: {2}", dayRecieved, typeText, genotypeText);
        stats.text = finalText;
    }

    private void Start()
    {
        ClearDescription();
    }
}
