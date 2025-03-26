using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class FlowerSpawnManager : MonoBehaviour
{
    public static FlowerSpawnManager Instance;
    
    [field:SerializeField] public List<Flower> Flowers;
    [field:SerializeField] public List<float> SubBudSpecialFlowersSpawnRates;
    [field:SerializeField] public List<float> MainBudFlowersSpawnRates;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }
}
