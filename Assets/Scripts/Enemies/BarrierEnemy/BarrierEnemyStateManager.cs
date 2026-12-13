using UnityEngine;

[System.Flags]
public enum Barrier
{
    Up = 1,
    Down = 2,
    Left = 4,
    Right = 8
}
public class BarrierEnemyStateManager : EnemyStateManager
{
    public Barrier barrier_placements;
    Barrier[] directions =
    {
        Barrier.Up,
        Barrier.Down,
        Barrier.Left,
        Barrier.Right
    };
    public GameObject barrierPrefab;

    void Start()
    {
        base.Start();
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
        switch (placement)
        {
            case Barrier.Up:
                {
                    Instantiate(barrierPrefab,transform.position + new Vector3(0f,0.5f,0f),Quaternion.identity);
                    break;
                }
        }
    }
}
