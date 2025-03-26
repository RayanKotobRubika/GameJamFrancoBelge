using UnityEngine;
using UnityEngine.InputSystem;
using Vector2 = UnityEngine.Vector2;

public class Player : MonoBehaviour
{
    [Range(0,1000)] public float Speed = 1000.0f;

    private Vector3 PlayerMovementInput;
    private Camera MainCamera;
    Rigidbody Rigidbody;
    void Start()
    {
        MainCamera = Camera.main;
        Rigidbody = GetComponent<Rigidbody>();
    }
    
    public void Attack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            print("Attack");
        }
    }

    void Update()
    {
        //transform.Translate(PlayerMovementInput * Time.deltaTime * Speed);
        Rigidbody.linearVelocity = PlayerMovementInput * Time.deltaTime * Speed;
       
    }
    public void SetMove(InputAction.CallbackContext ctx)
    {
        if (MainCamera == null) {return;}

        //Vector3 cameraFront = new Vector3(MainCamera.transform.up.x, 0, MainCamera.transform.up.z) * ctx.ReadValue<Vector2>().y; //Camera 90° 0 90°
        Vector3 cameraFront = new Vector3(MainCamera.transform.forward.x, 0, MainCamera.transform.forward.z) * ctx.ReadValue<Vector2>().y;
        Vector3 cameraRight = new Vector3(MainCamera.transform.right.x, 0, MainCamera.transform.right.z) * ctx.ReadValue<Vector2>().x;

        PlayerMovementInput = cameraFront;
        PlayerMovementInput += cameraRight;

        //Rotation
        if (PlayerMovementInput == Vector3.zero) { return; }
        Vector3 Direction = new Vector3(-PlayerMovementInput.z, 0, PlayerMovementInput.x);
        Rigidbody.rotation = Quaternion.LookRotation(Direction, Vector3.up);
    }
}