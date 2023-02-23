using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GeneCriteria
{
    public Genes targetGene;
    public AllelPair[] allowedCombinations;

    public bool IsCompatabile(AllelPair allels)
    {
        foreach(AllelPair allelPair in allowedCombinations)
        {
            if(allelPair.GetName() == allels.GetName())
            {
                return true;
            }
        }

        return false;
    }
}

[System.Serializable]
public class ItemCriteria
{    
    public int itemTypeReference;
    public GeneCriteria[] geneCriterias;
}
