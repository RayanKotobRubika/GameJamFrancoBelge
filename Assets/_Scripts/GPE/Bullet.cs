using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody Rigidbody;
    [Range(1,10)] public float Speed;
    public float LifeSpan = 10.0f;
    public int Damage = 1;

    void Start()
    {
        Rigidbody.AddForce(transform.forward * Speed * 100);
        Destroy(gameObject, LifeSpan);
        Physics.IgnoreCollision(GetComponent<Collider>(),transform.parent.GetComponent<Collider>());
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<IDamageable>() != null)
        {
            collision.gameObject.GetComponent<IDamageable>().GetDamage(Damage);
        }
        Destroy(gameObject);
    }
}