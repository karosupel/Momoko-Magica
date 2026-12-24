using UnityEngine;
using UnityEngine.UI;

public class SchoolHealthScript : HealthScript
{
    [SerializeField] Slider schoolHpBar;
    protected new void Start()
    {
        base.Start();
        schoolHpBar.value = maxHp;
    }
    public override void GetHit(float amount, DamageInfo? damageInfo = null)
    {
        if(currentHp - amount <= 0)
        {
            currentHp = 0;
            Debug.Log("game over");
            Time.timeScale = 0;
        }
        else
        {
            currentHp -= amount;
            Debug.Log(gameObject.name + " currenthp: " + currentHp);
        }
        schoolHpBar.value = currentHp;
    }
}
