using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int _maxFlowerAmount;
    public List<Flower> Flowers { get; private set; }

    private void Awake()
    {
        _maxFlowerAmount--;
    }

    private void Update()
    {
        
    }

    public bool AddFlower(Flower flower)
    {
        if (Flowers.Count < _maxFlowerAmount)
        {
            Flowers.Add(flower);
            return true;
        }

        return false;
    }
}
