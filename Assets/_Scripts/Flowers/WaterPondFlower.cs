using UnityEngine;

public class WaterPondFlower : Flower
{
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        
        if (FlowerState != FlowerState.Throwed) return;
        
        if (other.TryGetComponent(out Enemy enemy))
        {
            enemy.GetDamage(damage);
        }
            
        Destroy(gameObject);
    }
    
}
