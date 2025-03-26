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
        Instantiate(rand <= _specialFlowersSpawnRate ? _specialFlower : _defaultFlower, pos, Quaternion.identity);
    }
    
    private Vector3 RandomPointInAnnulus(Vector3 origin, float minRadius, float maxRadius) {
        float angle = Random.value * Mathf.PI * 2f;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    
        float minRadiusSquared = minRadius * minRadius;
        float maxRadiusSquared = maxRadius * maxRadius;
        float distance = Mathf.Sqrt(Random.value * (maxRadiusSquared - minRadiusSquared) + minRadiusSquared);
    
        Vector3 position = new Vector3(direction.x, 0, direction.y) * distance;
        return origin + position;
    }
}
