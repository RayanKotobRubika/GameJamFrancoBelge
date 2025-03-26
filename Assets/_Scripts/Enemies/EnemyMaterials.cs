using System;
using UnityEngine;

public class EnemyMaterials : MonoBehaviour
{
    [field: SerializeField] public int Amount;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerInventory playerInventory)) return;
        
        playerInventory.PickupMaterials(Amount);
        Destroy(gameObject);
    }
}
