using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable
{
    [field:SerializeField] public int HealthPoints { get; set; }
    [field:SerializeField] public int Damage { get; set; }
    [field: SerializeField] public int MaterialsAmount { get; private set; } = 5;
    [SerializeField] private EnemyMaterials _materialsPrefab;

    public EnemyDamage DamageEvent;
    public NavMeshAgent NavAgent;
    public bool CanNavigate;
    private GameObject Target; 

    void Start()
    {
        DamageEvent.onTriggerEnter.AddListener(DamageTrigger);
        StartCoroutine(ManagerLinking());
    }

    private IEnumerator ManagerLinking()
    {
        yield return null;
        BudsManager.BudsManagerInstance.NewEnemy(this);
        NewTarget();
    }

    public void NewTarget()
    {
        Target = BudsManager.BudsManagerInstance.GetClosestBud(this, out CanNavigate);
        if (CanNavigate)
        {
            NavAgent.destination = Target.transform.position;
        }
    }

    void IDamageable.Death()
    {
        //Play VFX or something
        EnemyMaterials em = Instantiate(_materialsPrefab, transform.position, Quaternion.identity);
        em.Amount = MaterialsAmount;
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
