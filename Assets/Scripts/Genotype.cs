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

    public AllelPair(bool first, bool second)
    {
        this.firstAllel = first;
        this.secondAllel = second;
    }

    public AllelPair() { }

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

    public Genotype() {}

    public Genotype CrossGenotype(Genotype foreginGene, int possibility = -1)
    {
        Debug.Log("STARTED CROSSING");
        if (gene != foreginGene.gene) return null;
        Genotype crossedGenotype = new Genotype(gene, allels);

        AllelPair[] combinations = new AllelPair[4]
        {
            new AllelPair(allels.firstAllel, foreginGene.allels.firstAllel),
            new AllelPair(allels.secondAllel, foreginGene.allels.firstAllel),
            new AllelPair(allels.firstAllel, foreginGene.allels.secondAllel),
            new AllelPair(allels.secondAllel, foreginGene.allels.secondAllel)
        };

        int random = possibility == -1 ? Random.Range(0, 4) : possibility;

        Debug.Log("CROSSING RESULT: " + random);

        crossedGenotype.allels = combinations[random];

        Debug.Log(crossedGenotype.allels.GetName());

        return crossedGenotype;
    }
}
