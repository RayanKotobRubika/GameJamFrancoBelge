using System.Collections;
using UnityEngine;

public class ExplosiveFlower : Flower
{
    [SerializeField] private float _aoeRadius;

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        
        if (FlowerState != FlowerState.Throwed) return;
        
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _aoeRadius);
            
        foreach (Collider hitCollider in hitColliders)
        {
            if (!hitCollider.TryGetComponent(out Enemy enemy)) continue;
            
            enemy.GetDamage(damage);
        }
            
        Destroy(gameObject);
    }
    
    
}
