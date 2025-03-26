using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [field:SerializeField] public int HealthPoints { get; set; }
    [field:SerializeField] public int Damage { get; set; }
    [field: SerializeField] public int MaterialsAmount { get; private set; } = 5;
    [SerializeField] private EnemyMaterials _materialsPrefab;

    public EnemyDamage onTriggerEnterEvent;

    void Start()
    {
        onTriggerEnterEvent.onTriggerEnter.AddListener(DamageTrigger);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void IDamageable.Death()
    {
        //Play VFX or something
        EnemyMaterials em = Instantiate(_materialsPrefab, transform.position, Quaternion.identity);
        em.Amount = MaterialsAmount;
        onTriggerEnterEvent.onTriggerEnter.RemoveListener(DamageTrigger);
        Destroy(gameObject);
    }

    void DamageTrigger(Collider collision)
    {
        if (collision.gameObject.GetComponent<IDamageable>() != null && collision.gameObject.tag != "Enemy")
        {
            collision.gameObject.GetComponent<IDamageable>().GetDamage(Damage);
            gameObject.GetComponent<IDamageable>().Death();
        }
    }
}
