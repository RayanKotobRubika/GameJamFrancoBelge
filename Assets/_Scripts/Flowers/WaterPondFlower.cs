using _Scripts.Audio;
using UnityEngine;

public class WaterPondFlower : Flower
{
    [SerializeField] private float _aoeRadius;
    [SerializeField] private float _slowDuration;
    [SerializeField] private float _slowFactor;
    [SerializeField] private GameObject puddleEffect;
    
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        
        if (FlowerState != FlowerState.Throwed) return;
        
        // Instantiate Puddle
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _aoeRadius);
            
        foreach (Collider hitCollider in hitColliders)
        {
            if (!hitCollider.TryGetComponent(out Enemy enemy)) continue;
            
            enemy.Slow(_slowDuration, _slowFactor);
            // Could Damage Here
            enemy.GetDamage(damage);
            
            var audioList = AudioList.Instance;
            audioList.PlayOneShot(audioList.flowerImpactBlue,audioList.flowerImpactBlueVolume);
        }
        
        Instantiate(puddleEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    
}
