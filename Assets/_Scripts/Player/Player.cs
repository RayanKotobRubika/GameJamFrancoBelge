using System;
using System.Collections.Generic;
using _Scripts.Player;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Vector2 = UnityEngine.Vector2;

public class Player : MonoBehaviour, IDamageable
{
    private Vector3 PlayerMovementInput;
    private Camera MainCamera;
    private Rigidbody Rigidbody;
    private Vector3 _startPos;
    [SerializeField] private GameObject AttackSocket;
    
    [SerializeField] private float _throwStrength;
    private Flower _activeFlower;
    private PlayerInventory _playerInventory;

    [SerializeField] private Animator Anim;

    [Header(("HeadBobbing"))] 
    [Range(0,1)] public float Xintensity;
    [Range(0,1)] public float Yintensity;
    [Range(0,45)] public float XRotIntensity;
    [Range(0,45)] public float YRotIntensity;
    public float BobSpeed;
    //public GameObject Hat;
    private float BobTimer;
    public SkinnedMeshRenderer Hat;
    private List<Material> HatMaterials = new List<Material>();


    private void Awake()
    {
        _playerInventory = GetComponent<PlayerInventory>();

        _startPos = transform.position;
    }

    
    [Header("MovementVariables")]
    [Range(0,20)] public float Speed = 5.0f;
    [SerializeField] private float maxSpeed;

    private bool _lookAround;
    
    //Animator Hashcode
    private static readonly int Plant1 = Animator.StringToHash("Plant");
    private static readonly int Throw = Animator.StringToHash("Throw");
    private static readonly int Pickup1 = Animator.StringToHash("Pickup");

    public float tweenDuration = 0.5f;
    void Start()
    {
        MainCamera = Camera.main;
        Rigidbody = GetComponent<Rigidbody>();
        MenuManager.Instance.characters.Add(gameObject);

        Hat.GetMaterials(HatMaterials);
        
        var targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
        transform.DOScale(targetScale, tweenDuration);
    }

    void Update()
    {
        if (_activeFlower == null)
            HoldFlower();
        else
            _activeFlower.transform.position = AttackSocket.transform.position;

        BobTimer += Time.deltaTime * (MathF.Abs(PlayerMovementInput.x) + MathF.Abs(PlayerMovementInput.z)) * BobSpeed;
        //BobTimer += Time.deltaTime * BobSpeed;
        //Hat.transform.position = new Vector3(Mathf.Cos(BobTimer) * Xintensity, Mathf.Sin(BobTimer) * Yintensity, 0);
        //Hat.transform.rotation = Quaternion.Euler(Mathf.Cos(BobTimer) * Xintensity, Mathf.Sin(BobTimer) * Yintensity, 0);

        foreach (var material in HatMaterials)
        {
            material.SetVector("_Position", new Vector3(Mathf.Cos(BobTimer) * Xintensity, Mathf.Sin(BobTimer) * Yintensity + Yintensity, 0));
            material.SetFloat("_XRotation", Mathf.Cos(BobTimer) * XRotIntensity);
            material.SetFloat("_YRotation", Mathf.Sin(BobTimer) * YRotIntensity);
        }

        //Hat.SetVector("_Position", new Vector3(Mathf.Cos(BobTimer) * Xintensity, Mathf.Sin(BobTimer) * Yintensity, 0));

    }

    public void Pickup()
    {
        Anim.SetTrigger(Pickup1);
    }
    
    public void Attack(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _activeFlower == null) return;

        ShootFlower();
        Anim.SetTrigger(Throw);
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
        if (!ctx.performed || _activeFlower == null || _playerInventory.Flowers.Count < _playerInventory.MaxFlowerAmount) return;

        PlantBud();
        Anim.SetTrigger(Plant1);
    }
    
    public void PauseGame(InputAction.CallbackContext ctx)
    {
        MenuManager.Instance.Pause();
    }

    private void HoldFlower()
    {
        if (_playerInventory.Flowers.Count == 0) return;
        
        _activeFlower = _playerInventory.Flowers[0];
        _activeFlower.transform.position = AttackSocket.transform.position;
        _activeFlower.Activate();
    }

    private void ShootFlower()
    {
        _activeFlower.Shoot(transform, _throwStrength);
        _playerInventory.Flowers.RemoveAt(0);
        _activeFlower = null;
    }

    private void PlantBud()
    {
        _activeFlower.Plant();
        _activeFlower = null;
    }

    /// Interface \\\
    public int HealthPoints { get; set; }
    public int Damage { get; set; }
    //Respawn
    public void GetDamage(int damage) { Death(); }
    public void Death()
    {
        transform.position = _startPos;
        _playerInventory.EmptyMaterials();
    }
}