using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Scripts.Audio;
using _Scripts.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class MainBud : Bud
{
    [SerializeField] private List<int> _materialsPerUpgrade;
    [SerializeField] private List<GameObject> _stateVisuals;
    public int _currentMaterials = 0;
    public float LevelDifficultyMultiplier = 1;
    private void Awake()
    {
        level = 0;
    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.R))
        {
            LevelUp();
        }

        if (MenuManager.Instance.CurrentGameState == GameState.End || level >= _materialsPerUpgrade.Count) return;
        
        if (_currentMaterials >= _materialsPerUpgrade[level])
            LevelUp();
    }

    protected override void Death()
    {
        base.Death();
        
        MenuManager.Instance.LoseGame();
    }

    protected override void SpawnFlower()
    {
        base.SpawnFlower();

        Vector3 pos = RandomPointInAnnulus(transform.position, spawnRadius.x, spawnRadius.y);

        float sum = FlowerSpawnManager.Instance.MainBudFlowersSpawnRates.TakeWhile((t, i) => i <= level).Sum();

        float rand = Random.Range(0, sum);

        float sum2 = 0;
        for (int i = 0; i < FlowerSpawnManager.Instance.MainBudFlowersSpawnRates.Count; i++)
        {
            sum2 += FlowerSpawnManager.Instance.MainBudFlowersSpawnRates[i];
            
            if (!(rand < sum2)) continue;
            
            Flower flower = Instantiate(FlowerSpawnManager.Instance.Flowers[i], pos, Quaternion.identity);
            flowers.Add(flower);
            return;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerInventory playerInventory)) return;
        
        AddMaterials(playerInventory.CurrentMaterials);
        playerInventory.EmptyMaterials();
    }

    public void AddMaterials(int amount)
    {
        if (amount == 0) return;
        
        _currentMaterials += amount;

        var audioList = AudioList.Instance;
        audioList.PlayOneShot(audioList.treePickUpMaterial,audioList.treePickUpMaterialVolume);
    }

    private void LevelUp()
    {
        _currentMaterials -= _materialsPerUpgrade[level];
        level++;
        if (level >= _materialsPerUpgrade.Count)
            MenuManager.Instance.WinGame();
        RefreshBudDisplay();
        
        var audioList = AudioList.Instance;
        audioList.PlayOneShot(audioList.treeLevelUp,audioList.treeLevelUpVolume);
        EnemyManager.EnemyManagerInstance.LevelTimer = 0;
        EnemyManager.EnemyManagerInstance.MainLevel += LevelDifficultyMultiplier;
    }

    private void RefreshBudDisplay()
    {
        
        
        foreach (GameObject visual in _stateVisuals)
        {
            visual.SetActive(false);
        }
        _stateVisuals[level].SetActive(true);
    }
}
