using System;
using System.Collections.Generic;
using _Scripts.Player;
using UnityEngine;
using Random = UnityEngine.Random;

public class Bud : MonoBehaviour, IDamageable
{
    [Header("HP")]
    [field: SerializeField] public int HealthPoints { get; set; }
    public int Damage { get; set; }
    [Header("General")]
    [SerializeField] protected int level;
    protected List<Flower> flowers = new List<Flower>();

    [Header("Flowers")]
    [SerializeField] protected Vector2 spawnRadius;
    [SerializeField] private Vector2 _flowerSpawnWindow = new Vector2(3f, 5f);
    private float _spawnTimer;
    [SerializeField] private int _maxFlowers = 10;

    private void Start()
    {
        ResetTimer();
        //BudsManager.BudsManagerInstance.BudsList.Add(gameObject);
        BudsManager.BudsManagerInstance.NewBud(gameObject);
    }

    protected virtual void Update()
    {
        if (MenuManager.Instance.CurrentGameState == GameState.Game)
            HandleFlowerSpawn();

        flowers.RemoveAll(flower => flower.FlowerState == FlowerState.Picked);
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
    
    public void GetDamage(int damage)
    {
        HealthPoints -= damage;
        if (HealthPoints <= 0)
        {
            Death();
        }
    }

    protected virtual void Death()
    {
        //Play VFX or something
        BudsManager.BudsManagerInstance.BudDestroyed(gameObject);
        Destroy(gameObject);
    }
    
    protected Vector3 RandomPointInAnnulus(Vector3 origin, float minRadius, float maxRadius) {
        float angle = Random.value * Mathf.PI * 2f;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    
        float minRadiusSquared = minRadius * minRadius;
        float maxRadiusSquared = maxRadius * maxRadius;
        float distance = Mathf.Sqrt(Random.value * (maxRadiusSquared - minRadiusSquared) + minRadiusSquared);
    
        Vector3 position = new Vector3(direction.x, 0, direction.y) * distance;
        return origin + position;
    }
}
