using System;
using System.Collections;
using _Scripts.Audio;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public enum FlowerState
{
    None,
    Pickable,
    Picked,
    ReadyToThrow,
    Throwed
}

public class Flower : MonoBehaviour
{
    [field:SerializeField] public int Level { get; private set; }
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private SphereCollider _collider;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _lifeSpan;
    [SerializeField] protected int damage;
    private PlayerInventory _playerInventory;
    public FlowerState FlowerState { get; private set; } = FlowerState.None;

    //[Header("Animations")]
    //[SerializeField] private float _scaleTime = 0.25f;

    public float baseTweenDuration = 0.3f;
    private void Start()
    {
        var targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
        transform.DOScale(targetScale, baseTweenDuration);
    }

    protected virtual void Update()
    {
        if (FlowerState == FlowerState.Pickable)
        {
            bool succeded = _playerInventory.AddFlower(this);
            
            if (succeded && _playerInventory.Flowers.Count > 0)
            {
                var audioList = AudioList.Instance;
                audioList.PlayOneShot(audioList.flowerPickUp,audioList.flowerPickUpVolume);
                Deactivate();
            }
        }
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (FlowerState != FlowerState.None) return;
        
        if (!other.TryGetComponent(out PlayerInventory playerInventory)) return;
            
        _playerInventory = playerInventory;
        FlowerState = FlowerState.Pickable;
    }
    
    protected virtual void OnTriggerExit(Collider other)
    {
        if (FlowerState != FlowerState.Pickable) return;
        
        if (other.GetComponent<PlayerInventory>() != _playerInventory) return;
        
        _playerInventory = null;
        FlowerState = FlowerState.None;
    }

    public void Activate()
    {
        _meshRenderer.enabled = true;
    }

    protected virtual void Deactivate()
    {
        FlowerState = FlowerState.Picked;
        _meshRenderer.enabled = false;
    }

    public void Shoot(Transform t, float throwStrength)
    {
        FlowerState = FlowerState.Throwed;
        Destroy(gameObject, _lifeSpan);
        _rigidbody.AddForce(t.forward * throwStrength, ForceMode.Impulse);
        var audioList = AudioList.Instance;
        audioList.PlayOneShot(audioList.flowerShooting,audioList.flowerShootingVolume);
    }

    public void Plant()
    {
        var budPosition = BudsManager.Instance.SubBudsPerLevel[Level].transform.position;
        budPosition = new Vector3(_playerInventory.transform.position.x, budPosition.y + _playerInventory.transform.position.y,
            _playerInventory.transform.position.z);
        Instantiate(BudsManager.Instance.SubBudsPerLevel[Level], budPosition, Quaternion.identity);
        Destroy(gameObject);
        _playerInventory.EmptyFlowers();
        var audioList = AudioList.Instance;
        audioList.PlayOneShot(audioList.flowerPlanting,audioList.flowerPlantingVolume);
    }
}
