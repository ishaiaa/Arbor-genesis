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
}
