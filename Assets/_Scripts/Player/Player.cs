using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class Player : MonoBehaviour
{

    public GameObject Bullet;

    private Vector3 PlayerMovementInput;
    private Camera MainCamera;
    private Rigidbody Rigidbody;
    [SerializeField] private GameObject AttackSocket;
    
    [SerializeField] private float _throwStrength;
    private Flower _activeFlower;
    private PlayerInventory _playerInventory;

    private void Awake()
    {
        _playerInventory = GetComponent<PlayerInventory>();
    }

    
    [Header("MovementVariables")]
    [Range(0,20)] public float Speed = 5.0f;
    [SerializeField] private float maxSpeed;

    private bool _lookAround;
    void Start()
    {
        MainCamera = Camera.main;
        Rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (_activeFlower == null)
            HoldFlower();
    }
    
    public void Attack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            GameObject bullet =  Instantiate(Bullet, AttackSocket.transform.position, transform.rotation);
            bullet.transform.SetParent(transform);
        }
    }

    void FixedUpdate()
    {
        Rigidbody.linearVelocity = PlayerMovementInput * Speed;
    }
    
    public void SetMove(InputAction.CallbackContext ctx)
    {
        if (MainCamera == null) {return;}

        Vector2 currentDir = ctx.ReadValue<Vector2>();
        PlayerMovementInput = new Vector3(currentDir.x, 0, currentDir.y);
        
        //Vector3 cameraFront = new Vector3(MainCamera.transform.up.x, 0, MainCamera.transform.up.z) * ctx.ReadValue<Vector2>().y;
        //Vector3 cameraRight = new Vector3(MainCamera.transform.right.x, 0, MainCamera.transform.right.z) * ctx.ReadValue<Vector2>().x;

        //PlayerMovementInput = cameraFront;
        //PlayerMovementInput += cameraRight;

        if (PlayerMovementInput == Vector3.zero) return;
        
        if (!_lookAround) Rigidbody.rotation = Quaternion.LookRotation(PlayerMovementInput, Vector3.up);
    }

    public void SetLook(InputAction.CallbackContext ctx)
    {
        Debug.Log(ctx.control.device.description.deviceClass);
        if(ctx.control.device.description.deviceClass == "Mouse") return;
        var lookDirection = ctx.ReadValue<Vector2>();

        if (lookDirection != Vector2.zero)
        {
            _lookAround = true;
            Rigidbody.rotation = Quaternion.LookRotation(new Vector3(lookDirection.x, 0, lookDirection.y), Vector3.up);
        }
        else _lookAround = false;
    }

    public void Plant(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            print("Plant");
        }
    }

    private void HoldFlower()
    {
        if (_playerInventory.Flowers.Count == 0) return;
        
        _activeFlower = _playerInventory.Flowers[0];
        _activeFlower.transform.SetParent(AttackSocket.transform);
        _activeFlower.transform.localPosition = Vector3.zero;
        _activeFlower.Activate();
        _playerInventory.Flowers.RemoveAt(0);
    }

    private void ShootFlower()
    {
        _activeFlower.Shoot(transform, _throwStrength);
        _activeFlower = null;
    }
}