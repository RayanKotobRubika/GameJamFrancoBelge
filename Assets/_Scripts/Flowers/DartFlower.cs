using _Scripts.Audio;
using UnityEngine;

public class DartFlower : Flower
{
    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        
        if (FlowerState != FlowerState.Throwed) return;
        
        if (other.TryGetComponent(out Enemy enemy))
        {
            enemy.GetDamage(damage);
            
            var audioList = AudioList.Instance;
            audioList.PlayOneShot(audioList.flowerImpactWhite,audioList.flowerImpactWhiteVolume);
        }
            
        Destroy(gameObject);
    }
}
