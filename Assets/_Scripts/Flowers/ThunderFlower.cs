using _Scripts.Audio;
using UnityEngine;

public class ThunderFlower : Flower
{
    [SerializeField] private float _aoeRadius;
    [SerializeField] private float _stunDuration;
    [SerializeField] private GameObject thunderEffect;

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        
        if (FlowerState != FlowerState.Throwed) return;
        
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _aoeRadius);
            
        foreach (Collider hitCollider in hitColliders)
        {
            if (!hitCollider.TryGetComponent(out Enemy enemy)) continue;
            
            enemy.Stun(_stunDuration);
            // Could Damage Here
            enemy.GetDamage(damage);
            
            var audioList = AudioList.Instance;
            audioList.PlayOneShot(audioList.flowerImpactYellow,audioList.flowerImpactYellowVolume);
        }

        //Destroy(Instantiate(thunderEffect, transform.position, Quaternion.identity),5f);
        Instantiate(thunderEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
