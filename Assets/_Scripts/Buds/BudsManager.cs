using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct EnemyTracker
{
    public Enemy EnemyTracking;
    public GameObject BudTracked;
}

public class BudsManager : MonoBehaviour
{
    public static BudsManager Instance;
    
    public List<SubBud> SubBudsPerLevel;
    public List<GameObject> BudsList;
    public static BudsManager BudsManagerInstance;
    public List<EnemyTracker> EnemyTrackerList;
    //Initializer
    private EnemyTracker EnemyStruct = new EnemyTracker();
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
        
        if (BudsManagerInstance != null) { Destroy(gameObject); }
        BudsManagerInstance = this;
    }

    public void NewEnemy(Enemy enemy)
    {
        EnemyStruct.EnemyTracking = enemy;
        EnemyStruct.BudTracked = gameObject;
        EnemyTrackerList.Add(EnemyStruct);
    }
    public void NewBud(GameObject bud)
    {
        BudsList.Add(bud);
        for (int i = 0; i < EnemyTrackerList.Count; i++)
        {
            EnemyTrackerList[i].EnemyTracking.NewTarget();
        }
    }

    public GameObject GetClosestBud(Enemy enemyRef, out bool success)
    {
        if (BudsList.Count == 0) { success = false; return null;}

        float closestDistance = float.PositiveInfinity;
        int closestIndex = 0;

        for (int i = 0; i < BudsList.Count; i++)
        {
            float localDistance = Vector3.SqrMagnitude(enemyRef.transform.position - BudsList[i].transform.position);
            if (localDistance < closestDistance)
            {
                closestDistance = localDistance;
                closestIndex = i;
            }
        }

        int enemyIndex = FindEnemy(enemyRef);
        if (enemyIndex >= 0)
        {
            EnemyStruct.EnemyTracking = enemyRef;
            EnemyStruct.BudTracked = BudsList[closestIndex];
            EnemyTrackerList[enemyIndex] = EnemyStruct;
        }

        success = true; return BudsList[closestIndex];
    }

    public void BudDestroyed(GameObject item)
    {
        for (int i = 0; i < BudsList.Count; i++)
        {
            if (item == BudsList[i])
            {
                BudsList.RemoveAt(i);
                EnemyListUpdater(item);
                break;
            }
        }
    }

    private void EnemyListUpdater(GameObject bud)
    {
        for (int i = 0; i < EnemyTrackerList.Count; i++)
        {
            if (bud == EnemyTrackerList[i].BudTracked)
            {
                EnemyTrackerList[i].EnemyTracking.NewTarget();
            }
        }
    }

    public void EnemyKilled(Enemy deadEnemy)
    {
        for (int i = 0; i < EnemyTrackerList.Count; i++)
        {
            if (deadEnemy == EnemyTrackerList[i].EnemyTracking)
            {
                EnemyTrackerList.RemoveAt(i);
                break;
            }
        }
    }
    public int FindEnemy(Enemy localEnemy)
    {
        for (int i = 0; i < EnemyTrackerList.Count; i++)
        {
            if (localEnemy == EnemyTrackerList[i].EnemyTracking)
            {
                return i;
            }
        }
        return -1;
    }
}