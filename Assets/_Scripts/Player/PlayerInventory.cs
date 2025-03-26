using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int _maxFlowerAmount;
    public List<Flower> Flowers { get; private set; } =  new List<Flower>();
    public int CurrentMaterials { get; private set; } = 0;

    private void Awake()
    {
        _maxFlowerAmount--;
    }

    public bool AddFlower(Flower flower)
    {
        if (Flowers.Count >= _maxFlowerAmount) return false;
        
        Flowers.Add(flower);
        
        return true;

    }

    public void PickupMaterials(int amount)
    {
        CurrentMaterials += amount;
    }

    public void EmptyMaterials()
    {
        CurrentMaterials = 0;
    }
}
