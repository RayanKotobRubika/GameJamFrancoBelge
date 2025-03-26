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
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private SphereCollider _collider;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _lifeSpan;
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

    public void Shoot(Transform transfrom, float throwStrength)
    {
        Destroy(gameObject, _lifeSpan);
        _rigidbody.AddForce(transfrom.forward * throwStrength, ForceMode.Impulse);
    }
}
