using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ShootingScript : MonoBehaviour
{
    private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    private float shotInterval = 2f;

    [Header("Projectiles Parameters")]

    private int numberOfProjectiles;
    private float damage;
    private float speed = 5f;

    public void Configure(ShootingEnemyStats stats)
    {
        if (stats == null)
        {
            Debug.LogError("ShootingScript requires ShootingEnemyStats.", this);
            return;
        }

        projectilePrefab = stats.projectilePrefab;
        shotInterval = stats.shotInterval;
        numberOfProjectiles = stats.numberOfProjectiles;
        damage = stats.projectileDamage;
        speed = stats.projectileSpeed;

        if (speed <= 0f)
            Debug.LogError("Shooting projectile speed must be greater than zero.", this);
    }

    private void Start()
    {
        if (speed <= 0f)
        {
            Debug.LogError("Shooting projectile speed must be greater than zero.", this);
            return;
        }
    }

    private IEnumerator ShootLoop()
    {
        EnemyStateManager enemyState = GetComponent<EnemyStateManager>();

        while (true)
        {
            if (enemyState == null)
            {
                yield break;
            }

            if (!enemyState.HasPassedEnemyTrigger)
            {
                yield return null;
                continue;
            }

            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            projectile.GetComponent<FireballScript>().SetStats(WaveManagerScript.Instance.GetPlayerPosition(), speed, damage);
            yield return new WaitForSeconds(shotInterval);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("ShootTrigger"))
        {
            StartCoroutine(ShootLoop());
        }
    }

    
}