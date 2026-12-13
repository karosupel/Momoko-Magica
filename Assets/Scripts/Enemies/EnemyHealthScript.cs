using UnityEngine;

public class EnemyHealthScript : HealthScript
{
    protected new void Start()
    {
        base.Start();
    }
    public override void GetHit(float amount, DamageInfo? damageInfo = null)
    {
        if(currentHp - amount <= 0)
        {
            currentHp = 0;
            Destroy(gameObject);
        }
        else
        {
            currentHp -= amount;
            Debug.Log(gameObject.name + " currenthp: " + currentHp);
        }
    }
}
