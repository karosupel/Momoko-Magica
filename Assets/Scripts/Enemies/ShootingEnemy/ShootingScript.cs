using UnityEngine;

public class ShootingScript : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    private float shotInterval = 2f;
    private bool isConfigured;

    [Header("Projectiles Parameters")]

    [SerializeField] int numberOfProjectiles = 1;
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
        numberOfProjectiles = Mathf.Max(1, numberOfProjectiles);
        isConfigured = projectilePrefab != null && firePoint != null;

        if (speed <= 0f)
            Debug.LogError("Shooting projectile speed must be greater than zero.", this);
        if (projectilePrefab == null)
            Debug.LogError("ShootingScript requires a projectile prefab.", this);
        if (firePoint == null)
            Debug.LogError("ShootingScript requires a fire point.", this);
    }

    private void Start()
    {
        if (speed <= 0f)
        {
            Debug.LogError("Shooting projectile speed must be greater than zero.", this);
            return;
        }
    }

    public void Shoot()
    {
        EnemyStateManager enemyState = GetComponent<EnemyStateManager>();

        if (!isConfigured || enemyState == null || !enemyState.HasPassedEnemyTrigger)
            return;

        if (WaveManagerScript.Instance == null)
        {
            Debug.LogError("ShootingScript requires WaveManagerScript.Instance.", this);
            return;
        }

        Vector2 playerPosition = WaveManagerScript.Instance.GetPlayerPosition();
        for (int i = 0; i < numberOfProjectiles; i++)
        {
            float angle = numberOfProjectiles == 1
                ? 0f
                : Mathf.Lerp(-15f, 15f, (float)i / (numberOfProjectiles - 1));

            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            FireballScript fireball = projectile.GetComponent<FireballScript>();
            if (fireball == null)
            {
                Debug.LogError("Projectile prefab requires a FireballScript.", projectile);
                Destroy(projectile);
                continue;
            }

            fireball.SetStats(playerPosition, speed, damage, angle);
        }
    }
}