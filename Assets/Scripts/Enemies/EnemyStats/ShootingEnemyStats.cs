using UnityEngine;

[CreateAssetMenu(
    menuName = "EnemyStats/EnemyShootStats"
)]
public class ShootingEnemyStats : EnemyStatistics
{
    public GameObject projectilePrefab;
    public float shotInterval = 2f;

    [Header("Projectiles Parameters")]

    public int numberOfProjectiles;
    public float projectileDamage;
    public float projectileSpeed = 5f;
}
