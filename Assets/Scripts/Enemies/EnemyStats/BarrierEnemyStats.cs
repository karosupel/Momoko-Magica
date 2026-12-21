using UnityEngine;

[CreateAssetMenu(
    menuName = "EnemyStats/EnemyBarrierStats"
)]
public class BarrierEnemyStats : EnemyStatistics
{
    public GameObject barrierPrefab;
    public float barrierMaxHp;
}
