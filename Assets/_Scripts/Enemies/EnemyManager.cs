using System.Collections.Generic;
using _Scripts.Player;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager EnemyManagerInstance;
    public List<BoxSpawner> Spawners;
    public float SpawnRateByMinutes;
    private float TotalWeight;

    public GameObject EnemyToSpawn;


    public AnimationCurve SpawnCurve;
    public float TimerProbability;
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
        
        TimerProbability += Time.deltaTime * SpawnCurve.Evaluate(BudsManager.BudsManagerInstance.BudsList.Count) * SpawnRateByMinutes;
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