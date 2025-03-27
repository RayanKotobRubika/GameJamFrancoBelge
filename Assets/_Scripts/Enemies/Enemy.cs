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

    public Animator Anim;

    public EnemyDamage DamageEvent;
    public NavMeshAgent NavAgent;
    public bool CanNavigate;
    private GameObject Target;

    private float _speed;
    private float _slowTimer;
    private float _slowFactor;
    private float _stunTimer;

    void Start()
    {
        DamageEvent.onTriggerEnter.AddListener(DamageTrigger);
        StartCoroutine(ManagerLinking());
        _speed = NavAgent.speed;
    }

    private void Update()
    {
        if (MenuManager.Instance.CurrentGameState == GameState.End)
        {
            NavAgent.speed = 0;
            return;
        }
        else
        {
            NavAgent.speed = _speed;
        }
        
        if (_stunTimer > 0)
        {
            _stunTimer -= Time.deltaTime;
            NavAgent.speed = 0;
            return;
        }
        else
        {
            NavAgent.speed = _speed;
        }

        if (_slowTimer > 0)
        {
            _slowTimer -= Time.deltaTime;
            NavAgent.speed = _speed * _slowFactor;
        }
        else
        {
            NavAgent.speed = _speed;
        }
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
        NavAgent.isStopped = true;
        Destroy(gameObject);
    }

    public UpdateFramerate slowMo;
    void DamageTrigger(Collider collision)
    {
        if (collision.gameObject.GetComponent<IDamageable>() != null && collision.gameObject.tag != "Enemy")
        {
            Anim.Play("swordslash");
            StartCoroutine(slowMo.SetupAnim());
            StartCoroutine(StopSlashing());
            
            collision.gameObject.GetComponent<IDamageable>().GetDamage(Damage);
            if (collision.gameObject.tag == "Player") return;
            
            StartCoroutine(KYS());
        }
    }

    private IEnumerator StopSlashing()
    {
        yield return new WaitForSeconds(1.25f);
        Anim.Play("RobotWalk");
        StartCoroutine(slowMo.SetupAnim());
    }

    IEnumerator KYS()
    {
        //EnemyMaterials em = Instantiate(_materialsPrefab, transform.position, Quaternion.identity);
        //em.Amount = MaterialsAmount;
        BudsManager.BudsManagerInstance.EnemyKilled(this);
        NavAgent.isStopped = true;
        yield return new WaitForSeconds(1.3f);
        Destroy(gameObject);
    }

    public void Slow(float duration, float slowFactor)
    {
        _slowFactor = slowFactor;
        _slowTimer = duration;
        // Play VFX ?
    }

    public void Stun(float duration)
    {
        _stunTimer = duration;
        // Play VFX
    }
}
