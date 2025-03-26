using UnityEngine;
using UnityEngine.Events;

public class EnemyDamage : MonoBehaviour
{
    void Start()
    {
        Physics.IgnoreCollision(GetComponent<Collider>(), transform.parent.GetComponent<Collider>());
    }

    public UnityEvent<Collider> onTriggerEnter;
    void OnTriggerEnter(Collider collision)
    {
        if (onTriggerEnter != null) onTriggerEnter.Invoke(collision);
    }
}