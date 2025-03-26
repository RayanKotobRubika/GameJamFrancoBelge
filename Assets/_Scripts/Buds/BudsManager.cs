using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BudsManager : MonoBehaviour
{
    public static BudsManager Instance;
    
    public List<SubBud> SubBudsPerLevel;
    public List<GameObject> BudsList;
    public static BudsManager BudsManagerInstance;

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

    public Vector3 GetClosestBud(Vector3 Position, out bool success)
    {
        if (BudsList.Count == 0) { success = false; return Vector3.zero;}

        float closestDistance = Vector3.SqrMagnitude(BudsList[0].transform.position - Position);
        int closestIndex = 0;

        for (int i = 1; i < BudsList.Count-1; i++)
        {
            float localDistance = Vector3.SqrMagnitude(BudsList[i].transform.position - Position);
            if (closestDistance > localDistance)
            {
                closestDistance = localDistance;
            }
        }
        success = true; return BudsList[closestIndex].transform.position;
    }

    public void RemoveFromList(GameObject item)
    {
        for (int i = 1; i < BudsList.Count - 1; i++)
        {
            if (item == BudsList[i])
            {
                BudsList.RemoveAt(i);
                break;
            }
        }
    }
}
