using System.Collections.Generic;
using _Scripts.Player;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager EnemyManagerInstance;
    public List<BoxSpawner> Spawners;
    public float SpawnRateByMinutes;
    private float TotalWeight;
    public float MainLevel;

    public GameObject EnemyToSpawn;


    public float TimerProbability;
    public AnimationCurve SpawnCurveByBuds;
    public AnimationCurve SpawnMultiplierByLevelTime;
    public float LevelTimer;
    private void Awake()
    {
        if (EnemyManagerInstance != null) { Destroy(gameObject); }
        EnemyManagerInstance = this;
        SpawnRateByMinutes /= 60;
    }

    public void AddASpawner(BoxSpawner SpawnerInstance, float Weight)
    {
        Spawners.Add(SpawnerInstance);
        TotalWeight += Weight;
    }

    void Update()
    {
        if (MenuManager.Instance.CurrentGameState != GameState.Game) return;

        LevelTimer += Time.deltaTime;

        float EvaluateMultiplier = SpawnMultiplierByLevelTime.Evaluate(LevelTimer) * SpawnCurveByBuds.Evaluate(BudsManager.BudsManagerInstance.BudsList.Count + MainLevel);
        TimerProbability += Time.deltaTime * EvaluateMultiplier *  SpawnRateByMinutes;
        if (TimerProbability > 1.0f)
        {
            TimerProbability--;
            float Weightindex = Random.Range(0, TotalWeight);
            float LocalWeight = 0.0f;
            for (int i = 0; i < Spawners.Count; i++)
            {
                LocalWeight += Spawners[i].Weight;
                if (Weightindex <= LocalWeight)
                {
                    Spawners[i].SpawnEnemy(EnemyToSpawn);
                    break;
                }
            }
        }
    }
}