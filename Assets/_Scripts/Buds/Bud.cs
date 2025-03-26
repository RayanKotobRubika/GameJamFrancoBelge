using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Bud : MonoBehaviour
{
    [Header("General")]
    [SerializeField] protected int level;
    [SerializeField] protected float budRadius;
    protected List<Flower> flowers = new List<Flower>();

    [SerializeField] protected float spawnRadius;
    [SerializeField] private Vector2 _flowerSpawnWindow = new Vector2(3f, 5f);
    private float _spawnTimer;
    [SerializeField] private int _maxFlowers = 10;

    private void Start()
    {
        ResetTimer();
    }

    private void Update()
    {
        HandleFlowerSpawn();
    }

    private void HandleFlowerSpawn()
    {
        if (flowers.Count >= _maxFlowers) return;
        
        _spawnTimer -= Time.deltaTime;
        
        if (!(_spawnTimer <= 0)) return;
        
        ResetTimer();
        SpawnFlower();
    }

    protected virtual void SpawnFlower()
    {}

    private void ResetTimer()
    {
        _spawnTimer = Random.Range(_flowerSpawnWindow.x, _flowerSpawnWindow.y);
    }
}
