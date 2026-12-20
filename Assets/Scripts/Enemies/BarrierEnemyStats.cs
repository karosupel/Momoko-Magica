using UnityEngine;

[CreateAssetMenu(
    menuName = "EnemyStats/EnemyBarrierStats"
)]
public class BarrierEnemyStats : EnemyStatistics
{
    public Barrier barrier_placements;
    public GameObject barrierPrefab;
    public float barrierMaxHp;
}
