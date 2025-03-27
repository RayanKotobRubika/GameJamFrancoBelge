using UnityEngine;

public class CharacterVFX : MonoBehaviour
{
    public GameObject VfxPrefab;  // Drag your VFX prefab here in the Inspector

    // This function is called by the Animation Event
    public void SpawnVFX()
    {
        // Spawn the VFX at the character's position, with no rotation
        Destroy(Instantiate(VfxPrefab, transform.position, Quaternion.identity),0.6f);
    }
}