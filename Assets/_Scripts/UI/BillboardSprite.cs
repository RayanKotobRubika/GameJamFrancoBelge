using UnityEngine;

public class BillboardSprite : MonoBehaviour
{
    private Transform _cameraTransform;
    private Vector3 _target;

    private void Awake()
    {
        _cameraTransform = Camera.main.transform;
        _target = _cameraTransform.position - transform.position;
    }

    private void Update()
    {
        transform.forward = _target;
    }
}
