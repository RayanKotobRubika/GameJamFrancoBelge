using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Scripts.Audio;
using _Scripts.Player;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class MainBud : Bud
{
    [SerializeField] private List<int> _materialsPerUpgrade;
    [SerializeField] private List<GameObject> _stateVisuals;
    public int _currentMaterials = 0;
    public float LevelDifficultyMultiplier = 1;

    public GameObject materialPrefabNoLogic;
    public List<PlayerInventory> closeCharacters;
    public float timeBetweenPickUp = 0.15f;
    public float tweenDuration = 0.3f;
    private float _pickUpTimer;
    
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

        if (closeCharacters.Count == 0) return;

        if (_pickUpTimer>0)
        {
            _pickUpTimer -= Time.deltaTime;
        }
        else
        {
            _pickUpTimer = timeBetweenPickUp;
            foreach (var character in closeCharacters)
            {
                if (character.CurrentMaterials > 0)
                {
                    character.RemoveMaterial();
                    var mat = Instantiate(materialPrefabNoLogic, character.transform);
                    mat.transform.SetParent(transform);
                    mat.transform.DOLocalMove(Vector3.zero, tweenDuration).OnComplete(() => RegisterNewMat(mat));
                }
            }
        }
    }

    private void RegisterNewMat(GameObject newMat)
    {
        AddMaterials(1);
        Destroy(newMat);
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
        
        closeCharacters.Add(playerInventory);
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out PlayerInventory playerInventory)) return;

        closeCharacters.Remove(playerInventory);
        if (closeCharacters.Count == 0) _pickUpTimer = 0;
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

    private Vector3 _startScale;
    private void RefreshBudDisplay()
    {
        _startScale = _stateVisuals[level].transform.localScale;
        _stateVisuals[level - 1].transform.DOScale(Vector3.zero, tweenDuration).OnComplete(UpscaleBud);
    }

    private void UpscaleBud()
    {
        _stateVisuals[level-1].SetActive(false);
        _stateVisuals[level].SetActive(true);
        _stateVisuals[level].transform.localScale = Vector3.zero;
        _stateVisuals[level].transform.DOScale(_startScale, tweenDuration);
    }
}
