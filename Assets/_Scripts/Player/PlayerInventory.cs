using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int _maxFlowerAmount;
    public List<Flower> Flowers { get; private set; } =  new List<Flower>();

    private void Awake()
    {
        _maxFlowerAmount--;
    }

    private void Update()
    {
        if (Flowers.Count == 0) return;
        Debug.Log(Flowers[0]);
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
