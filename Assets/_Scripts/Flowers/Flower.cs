using System;
using System.Collections;
using UnityEngine;

public class Flower : MonoBehaviour
{
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private SphereCollider _collider;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _lifeSpan;
    private PlayerInventory _playerInventory;
    private bool _pickable = false;
    private bool _throwed = false;

    [Header("Animations")]
    [SerializeField] private float _scaleTime = 0.25f;

    private void Update()
    {
        if (_pickable)
        {
            bool succeded = _playerInventory.AddFlower(this);
            Debug.Log(succeded);
            
            if (succeded && _playerInventory.Flowers.Count > 0)
                Deactivate();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerInventory playerInventory)) return;
        
        _playerInventory = playerInventory;
        _pickable = true;
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerInventory>() != _playerInventory) return;
        
        _playerInventory = null;
        _pickable = false;
    }

    public void Activate()
    {
        _meshRenderer.enabled = true;
        _collider.enabled = true;
    }

    private void Deactivate()
    {
        _pickable = false;
        _meshRenderer.enabled = false;
        _collider.enabled = false;
    }

    public void Shoot(Transform transfrom, float throwStrength)
    {
        transform.SetParent(null);
        Destroy(gameObject, _lifeSpan);
        _rigidbody.AddForce(transfrom.rotation.eulerAngles * throwStrength, ForceMode.Impulse);
    }
}
