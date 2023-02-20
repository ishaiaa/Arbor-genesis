using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Item
{
    public int itemTypeReference;
    public string description;
    public bool isGenotypeVisible;
    public Genotype[] itemGenotype;
}
