using UnityEngine;
public interface IDamageable
{
    public int HealthPoints { get; set; }
    public int Damage { get; set; }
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
        
    }
}
