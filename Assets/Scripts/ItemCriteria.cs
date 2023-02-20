using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GeneCriteria
{
    public Genes targetGene;
    public AllelPair[] allowedCombinations;
}

[System.Serializable]
public class ItemCriteria
{    
    public ItemType itemType;
    public GeneCriteria[] geneCriterias;
}
