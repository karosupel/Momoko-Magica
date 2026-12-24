using System.Collections.Generic;
using UnityEngine;

[System.Flags]
public enum Barrier
{
    None = 0,
    Up = 1,
    Down = 2,
    Left = 4,
    Right = 8
}

public class BarrierEnemyStateManager : EnemyStateManager
{
    [SerializeField] private BarrierEnemyStats barrierEnemyStats;
    [SerializeField] private BarrierPlacements barrierPlacementsStats;
    public override EnemyStatistics enemyStats => barrierEnemyStats;
    public Barrier barrier_placements;
    private readonly Barrier[] directions =
    {
        Barrier.Up,
        Barrier.Down,
        Barrier.Left,
        Barrier.Right
    };
    private readonly Dictionary<Barrier, GameObject> spawnedBarriers = new Dictionary<Barrier, GameObject>();
    private GameObject barrierPrefab;

    protected override void Start()
    {
        base.Start();

        if (barrierEnemyStats == null || barrierPlacementsStats == null)
        {
            Debug.LogError("BarrierEnemyStateManager requires BarrierEnemyStats and barrier Placements", this);
            return;
        }

        barrier_placements = barrierPlacementsStats.barrier_placements;
        barrierPrefab = barrierEnemyStats.barrierPrefab;

        foreach (Barrier direction in directions)
        {
            if ((barrier_placements & direction) != 0)
            {
                SpawnBarriers(direction);
            }
        }
    }

    void SpawnBarriers(Barrier placement)
    {
        Vector3 position;
        Quaternion rotation;

        switch (placement)
        {
            case Barrier.Up:
                position = transform.position + new Vector3(0f, 0.5f, 0f);
                rotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            case Barrier.Down:
                position = transform.position - new Vector3(0f, 0.5f, 0f);
                rotation = Quaternion.Euler(0f, 0f, -90f);
                break;
            case Barrier.Left:
                position = transform.position - new Vector3(0.5f, 0f, 0f);
                rotation = Quaternion.identity;
                break;
            case Barrier.Right:
                position = transform.position + new Vector3(0.5f, 0f, 0f);
                rotation = Quaternion.Euler(0f, 0f, 180f);
                break;
            default:
                return;
        }

        spawnedBarriers[placement] = Instantiate(barrierPrefab, position, rotation, transform);
    }

    public bool HasBarrier(Barrier placement)
    {
        return (barrier_placements & placement) != 0;
    }

    public void RemoveBarrier(Barrier placement)
    {
        if (!HasBarrier(placement))
            return;

        barrier_placements &= ~placement;

        if (spawnedBarriers.TryGetValue(placement, out GameObject barrier))
        {
            if (barrier != null)
                Destroy(barrier);

            spawnedBarriers.Remove(placement);
        }
    }
}
