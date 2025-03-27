using _Scripts.Audio;
using UnityEngine;

public class ExplosiveFlower : Flower
{
    [SerializeField] private float _aoeRadius;
    [SerializeField] private GameObject explosionEffect;

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        
        if (FlowerState != FlowerState.Throwed) return;
        
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _aoeRadius);
            
        foreach (Collider hitCollider in hitColliders)
        {
            if (!hitCollider.TryGetComponent(out Enemy enemy)) continue;
            
            enemy.GetDamage(damage);
            
            var audioList = AudioList.Instance;
            audioList.PlayOneShot(audioList.flowerImpactRed,audioList.flowerImpactRedVolume);
        }

        Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
