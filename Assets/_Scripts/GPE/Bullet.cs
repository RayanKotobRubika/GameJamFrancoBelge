using UnityEngine;
using UnityEngine.Audio;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody Rigidbody;
    [Range(1,10)] public float Speed;
    public float LifeSpan = 10.0f;
    void Start()
    {
        Rigidbody.AddForce(transform.forward * Speed * 100);
        Destroy(gameObject, LifeSpan);
        Physics.IgnoreCollision(GetComponent<Collider>(),transform.parent.GetComponent<Collider>());
    }

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //   Destroy(gameObject);
    //}
}
