using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Item
{
    public int itemTypeReference;
    public string description;
    public int recievedOnDay;
    public bool isGenotypeVisible;
    public Genotype[] itemGenotype;

    public Genotype GetGenotypeData(Genes gene)
    {
        foreach(Genotype genoType in itemGenotype)
        {
            if (genoType.gene == gene)
                return genoType;
        }

        return null;
    }

    public bool Equals(Item comparedItem)
    {
        if (itemTypeReference != comparedItem.itemTypeReference)        return false;
        if (!description.Equals(comparedItem.description))                    return false;
        if (isGenotypeVisible != comparedItem.isGenotypeVisible)        return false;
        if (itemGenotype.Length != comparedItem.itemGenotype.Length)    return false;

        foreach(Genotype genotype in itemGenotype)
        {
            Genotype comparedItemGenotype = comparedItem.GetGenotypeData(genotype.gene);
            if (comparedItemGenotype == null) return false;
            if (genotype.allels.GetID() != comparedItemGenotype.allels.GetID()) return false;
        }
        
        return true;
    }

    public bool EqualsStrict(Item comparedItem)
    {
        if (itemTypeReference != comparedItem.itemTypeReference)        return false;
        if (!description.Equals(comparedItem.description))                    return false;
        if (isGenotypeVisible != comparedItem.isGenotypeVisible)        return false;
        if (itemGenotype.Length != comparedItem.itemGenotype.Length)    return false;
        if (recievedOnDay != comparedItem.recievedOnDay)                return false;

        foreach (Genotype genotype in itemGenotype)
        {
            Genotype comparedItemGenotype = comparedItem.GetGenotypeData(genotype.gene);
            if (comparedItemGenotype == null) return false;
            if (genotype.allels.GetID() != comparedItemGenotype.allels.GetID()) return false;
        }

        return true;
    }

    public bool EqualsNoDescription(Item comparedItem)
    {
        if (itemTypeReference != comparedItem.itemTypeReference) return false;
        if (itemGenotype.Length != comparedItem.itemGenotype.Length) return false;

        foreach (Genotype genotype in itemGenotype)
        {
            Genotype comparedItemGenotype = comparedItem.GetGenotypeData(genotype.gene);
            if (comparedItemGenotype == null) return false;
            if (genotype.allels.GetID() != comparedItemGenotype.allels.GetID()) return false;
        }

        return true;
    }

    public Item Clone()
    {
        Item returnItem = new Item();

        returnItem.itemTypeReference = itemTypeReference;
        returnItem.description = description;
        returnItem.recievedOnDay = recievedOnDay;
        returnItem.isGenotypeVisible = isGenotypeVisible;
        returnItem.itemGenotype = itemGenotype;
        
        return returnItem;
    }

    public Item CrossGenotypes(Item item)
    {
        Item newItem = this.Clone();

        if (item.itemGenotype.Length != newItem.itemGenotype.Length) return null;

        List<Genotype> newGenotype = new List<Genotype>();
 
        foreach(Genotype genes in newItem.itemGenotype)
        {
            Genotype myGenes = item.GetGenotypeData(genes.gene);
            if (myGenes == null) return null;

            Genotype test = genes.CrossGenotype(myGenes);
            Debug.Log(test.allels.GetName());
            newGenotype.Add(test);
        }

        newItem.itemGenotype = newGenotype.ToArray();
        return newItem;
    }
}
