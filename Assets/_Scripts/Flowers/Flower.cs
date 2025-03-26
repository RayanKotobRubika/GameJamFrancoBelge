using System;
using System.Collections;
using UnityEngine;

public class Flower : MonoBehaviour
{
    private MeshRenderer _meshRenderer;
    private Rigidbody _rigidbody;
    private PlayerInventory _playerInventory;
    private bool _pickable = false;

    [Header("Animations")]
    [SerializeField] private float _scaleTime = 0.25f;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        if (_pickable)
        {
            bool succeded = _playerInventory.AddFlower(this);
            
            if (succeded)
                PickedUpLogic();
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
        if (other.gameObject != _playerInventory.gameObject) return;
        
        _playerInventory = null;
        _pickable = false;
    }

    public void ActivateMeshRenderer()
    {
        _meshRenderer.enabled = true;
    }

    private void PickedUpLogic()
    {
        _meshRenderer.enabled = false;
    }

    public void Shoot(Transform transfrom, float throwStrength)
    {
        transform.SetParent(null);
        _rigidbody.AddForce(transfrom.rotation.eulerAngles * throwStrength, ForceMode.Impulse);
    }
}
