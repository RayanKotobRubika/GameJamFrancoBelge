using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerInventory : MonoBehaviour
{
    public int MaxFlowerAmount { get; private set; } = 6;
    public List<Flower> Flowers { get; private set; } =  new List<Flower>();
    public int CurrentMaterials { get; private set; } = 0;

    [SerializeField] private Player PlayerRef;

    private void Awake()
    {
        //MaxFlowerAmount--;
    }

    public bool AddFlower(Flower flower)
    {
        if (Flowers.Count >= MaxFlowerAmount) return false;
        
        Flowers.Add(flower);
        PlayerRef.Pickup();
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
    
    public void RemoveMaterial()
    {
        CurrentMaterials--;
    }

    public void EmptyFlowers()
    {
        Flowers.Clear();
    }
}
