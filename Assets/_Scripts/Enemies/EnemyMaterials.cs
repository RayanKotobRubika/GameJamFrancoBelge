using DG.Tweening;
using UnityEngine;

public class EnemyMaterials : MonoBehaviour
{
    [field: SerializeField] public int Amount;
    [field: SerializeField] public float tweenDuration = 0.3f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerInventory playerInventory)) return;
        
        playerInventory.PickupMaterials(Amount);

        transform.parent = other.transform;
        transform.DOLocalMove(Vector3.zero, tweenDuration).OnComplete(() => Destroy(gameObject));
        
        enabled = false;
    }
}
