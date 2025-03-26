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
        Vector2 circlePos = Random.insideUnitCircle * spawnRadius;
        Vector3 pos = new Vector3(circlePos.x, 0, circlePos.y);
        pos += transform.position;
        
        float rand = Random.Range(0, 100);
        Instantiate(rand <= _specialFlowersSpawnRate ? _specialFlower : _defaultFlower, pos, Quaternion.identity);
    }
}
