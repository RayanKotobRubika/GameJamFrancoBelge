using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SubBud : Bud
{
    private float _specialFlowersSpawnRate;
    private Flower _defaultFlower;
    private Flower _specialFlower;

    private void Awake()
    {
        _specialFlowersSpawnRate = FlowerSpawnManager.Instance.SubBudSpecialFlowersSpawnRates[level];
        _defaultFlower = FlowerSpawnManager.Instance.Flowers[0];
        _specialFlower = FlowerSpawnManager.Instance.Flowers[level];
    }
    
    protected override void SpawnFlower()
    {
        base.SpawnFlower();
        
        Vector3 pos = RandomPointInAnnulus(transform.position, spawnRadius.x, spawnRadius.y);
        
        float rand = Random.Range(0, 100);
        Flower flower = Instantiate(rand <= _specialFlowersSpawnRate ? _specialFlower : _defaultFlower, pos, Quaternion.identity);
        flowers.Add(flower);
    }
}
