using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class PlayerHealthScript : HealthScript
{
    [SerializeField] Slider playerHpBar;
    private TextMeshProUGUI hpText;

    protected new void Start()
    {
        base.Start();
        playerHpBar.value = maxHp;
        hpText = playerHpBar.GetComponentInChildren<TextMeshProUGUI>();
        hpText.text = currentHp.ToString() + "/" + maxHp.ToString();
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
        }
        playerHpBar.value = currentHp;
        hpText.text = currentHp.ToString() + "/" + maxHp.ToString();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Boss"))
        {
            GetHit(other.GetComponent<BossStateManager>().Damage);
            return;
        }
        if(other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {         
            GetHit(other.GetComponent<EnemyStateManager>().Damage);
        }   
    }

    public void Heal(float amount)
    {
        if(currentHp + amount >= maxHp)
        {
            currentHp = maxHp;
        }
        else
        {
            currentHp += amount;
        }
        playerHpBar.value = currentHp;
        hpText.text = currentHp.ToString() + "/" + maxHp.ToString();
    }

    public void AddMaxHealth(float amount)
    {
        amount = Mathf.Max(0f, amount);
        maxHp += amount;
        currentHp += amount;

        if (playerHpBar != null)
        {
            playerHpBar.maxValue = maxHp;
            playerHpBar.value = currentHp;
        }

        if (hpText != null)
            hpText.text = currentHp.ToString() + "/" + maxHp.ToString();
    }

}
