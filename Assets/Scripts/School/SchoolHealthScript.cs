using UnityEngine;

public class SchoolHealthScript : HealthScript
{
    public override void GetHit(float amount)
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
    }
}
