using System;
using System.Collections;
using _Scripts.Player;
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

    private float _speed;

    void Start()
    {
        DamageEvent.onTriggerEnter.AddListener(DamageTrigger);
        StartCoroutine(ManagerLinking());
        _speed = NavAgent.speed;
    }

    private void Update()
    {
        NavAgent.speed = MenuManager.Instance.CurrentGameState == GameState.End ? 0 : _speed;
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
    
    public void GetDamage(int damage)
    {
        HealthPoints -= damage;
        if (HealthPoints <= 0)
        {
            Death();
        }
    }

    public void Death()
    {
        //Play VFX or something
        EnemyMaterials em = Instantiate(_materialsPrefab, transform.position, Quaternion.identity);
        em.Amount = MaterialsAmount;
        BudsManager.BudsManagerInstance.EnemyKilled(this);
        Destroy(gameObject);
    }

    void DamageTrigger(Collider collision)
    {
        if (collision.gameObject.GetComponent<IDamageable>() != null && collision.gameObject.tag != "Enemy")
        {
            if (collision.gameObject.tag == "Player")
            {
                collision.gameObject.GetComponent<IDamageable>().GetDamage(Damage);
                return;
            }
            collision.gameObject.GetComponent<IDamageable>().GetDamage(Damage);
            gameObject.GetComponent<IDamageable>().Death();
        }
    }
}
