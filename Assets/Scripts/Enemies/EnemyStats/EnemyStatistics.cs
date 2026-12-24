using UnityEngine;

[CreateAssetMenu(
    fileName = "EnemyBaseStats",
    menuName = "EnemyStats/EnemyBaseStats"
)]
public class EnemyStatistics : ScriptableObject
{
    public float speed;
    public float frequency;
    public float magnitude;
    public float enemyStopDistance;
    
    public float attackRange;
    public float damage;
    public float damageTimeInterval;
    public float stunDuration;
}
