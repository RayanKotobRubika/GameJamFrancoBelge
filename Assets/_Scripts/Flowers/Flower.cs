using System;
using System.Collections;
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
    [SerializeField] private int _damage;
    private PlayerInventory _playerInventory;
    public FlowerState FlowerState { get; private set; } = FlowerState.None;

    [Header("Animations")]
    [SerializeField] private float _scaleTime = 0.25f;

    private void Update()
    {
        if (FlowerState == FlowerState.Pickable)
        {
            bool succeded = _playerInventory.AddFlower(this);
            
            if (succeded && _playerInventory.Flowers.Count > 0)
                Deactivate();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (FlowerState == FlowerState.None)
        {
            if (!other.TryGetComponent(out PlayerInventory playerInventory)) return;
            
            _playerInventory = playerInventory;
            FlowerState = FlowerState.Pickable;
        }

        if (FlowerState == FlowerState.Throwed)
        {
            
            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.GetDamage(_damage);
            }
            
            Destroy(gameObject);
            
        }
    }
    
    private void OnTriggerExit(Collider other)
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

    private void Deactivate()
    {
        FlowerState = FlowerState.Picked;
        _meshRenderer.enabled = false;
    }

    public void Shoot(Transform t, float throwStrength)
    {
        FlowerState = FlowerState.Throwed;
        Destroy(gameObject, _lifeSpan);
        _rigidbody.AddForce(t.forward * throwStrength, ForceMode.Impulse);
    }

    public void Plant()
    {
        StartCoroutine(PlantCoroutine());
    }

    private IEnumerator PlantCoroutine()
    {
        yield return new WaitForSeconds(Level * 1.5f);
        
        Instantiate(BudsManager.Instance.SubBudsPerLevel[Level], _playerInventory.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
