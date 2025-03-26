using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class Player : MonoBehaviour
{
    [Range(0,20)] public float Speed = 5.0f;

    public GameObject Bullet;

    private Vector3 PlayerMovementInput;
    private Camera MainCamera;
    private Rigidbody Rigidbody;
    [SerializeField] private GameObject AttackSocket;
    void Start()
    {
        MainCamera = Camera.main;
        Rigidbody = GetComponent<Rigidbody>();
    }
    
    public void Attack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            GameObject bullet =  Instantiate(Bullet, AttackSocket.transform.position, transform.rotation);
            bullet.transform.SetParent(transform);
        }
    }

    void Update()
    {
        Rigidbody.linearVelocity = PlayerMovementInput * (Time.deltaTime * Speed * 100);
    }
    public void SetMove(InputAction.CallbackContext ctx)
    {
        if (MainCamera == null) {return;}

        Vector2 currentDir = ctx.ReadValue<Vector2>().normalized;
        PlayerMovementInput = new Vector3(currentDir.x, 0, currentDir.y);
        
        //Vector3 cameraFront = new Vector3(MainCamera.transform.up.x, 0, MainCamera.transform.up.z) * ctx.ReadValue<Vector2>().y;
        //Vector3 cameraRight = new Vector3(MainCamera.transform.right.x, 0, MainCamera.transform.right.z) * ctx.ReadValue<Vector2>().x;

        //PlayerMovementInput = cameraFront;
        //PlayerMovementInput += cameraRight;

        //Rotation
        if (PlayerMovementInput == Vector3.zero) { return; }
        //Vector3 Direction = new Vector3(PlayerMovementInput.x, 0, PlayerMovementInput.z);
        Rigidbody.rotation = Quaternion.LookRotation(PlayerMovementInput, Vector3.up);
    }

    public void Plant(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            print("Plant");
        }
    }
}