using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Genes
{
    Color,
    Size,
    Edible,
    Healthy,
}

[System.Serializable]
public class AllelPair
{
    public bool firstAllel;
    public bool secondAllel;

    public string GetName()
    {
        if (firstAllel != secondAllel)      return "Heterozygota";
        if (firstAllel)    return "Homozygota dominatywna";
        return "Homozygota recesywna";
    }

    public byte GetID()
    {
        if (firstAllel != secondAllel) return 1;
        if (firstAllel) return 2;
        return 0;
    }
}

[System.Serializable]
public class Genotype
{
    public Genes gene;
    public AllelPair allels;

    public Genotype(Genes type, AllelPair genesPair)
    {
        gene = type;
        allels = genesPair;
    }
}
