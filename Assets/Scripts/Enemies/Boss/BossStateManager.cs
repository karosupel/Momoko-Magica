using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStateManager : MonoBehaviour
{
    BossBaseState currentState;
    BossMoveState bossMove = new BossMoveState();
    BossFirstPhase bossFirstPhase = new BossFirstPhase();
    BossSecondPhase bossSecondPhase = new BossSecondPhase();
    BossRelocateState bossRelocate = new BossRelocateState();

    public BossBaseState currentAttackPhase;
    public Rigidbody2D rb;
    public Collider2D hitbox;
    public float Damage = 20f; //bazowy damage za wejście w bossa
    public Animator animator;

    [Header("Barriers")]
    [SerializeField] Barrier barrier_placements =
        Barrier.Up | Barrier.Down | Barrier.Left | Barrier.Right;
    [SerializeField] GameObject barrierPrefab;
    [SerializeField] float barrierMaxHp = 10f;
    [SerializeField] float barrierOffset = 0.5f;
    private readonly Dictionary<Barrier, GameObject> spawnedBarriers = new Dictionary<Barrier, GameObject>();
    private readonly Dictionary<Barrier, float> barrierHp = new Dictionary<Barrier, float>();

    [Header("Move State Parameters")]
    public float yToStop = 0f; //na którym y ma sie zatrzymać i zacząć atakować
    public float yToPlayEnterAnimation = 2f;
    public float speed = 1f;
    public float frequency = 6f;

    [Header("Relocate State")]
    public Collider2D range;
    public float offset = 0.5f;

    [Header("First Phase")]
    public GameObject projectilePrefab;
    public GameObject smallProjectilePrefab;
    public int amountOfSmallProjectiles;
    public float speedOfSmallProjectiles;
    public float bigProjectileSpeed = 5f;
    public float bigProjectileDamage = 2f;
    public float smallProjectileDamage = 1f;
    public float bigProjectileScale = 2f;
    public float smallProjectileScale = 0.75f;
    public float splitDelay = 1f;
    public float firstPhaseCooldown = 3f;
    public int firstAttacksToRelocate = 0;

    [Header("Second Phase")]
    public GameObject wallProjectilePrefab;
    public int wallProjectileCount = 9;
    public float wallSpacing = 0.75f;
    public int holeSize = 2;
    public int holeCount = 1;
    public float wallProjectileSpeed = 5f;
    public float wallProjectileDamage = 2f;
    public float wallProjectileScale = 1.5f;
    public float wallDistance = 4f;
    public float secondPhaseCooldown = 4f;
    public int secondAttacksToRelocate = 0;

    private int firstAttacksSinceRelocate;
    private int secondAttacksSinceRelocate;

    [Header("Combat")]
    public Transform firePoint;

    public bool IsIntroImmune { get; set; } = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<Collider2D>();
        IsIntroImmune = true;
        if (animator != null)
        {
            animator.SetBool("FirstPhase", true);
            animator.SetBool("isRelocating", false);
        }
        SpawnBarriers();
        currentState = bossMove;
        currentState.EnterState(this);

        if (TryGetComponent(out BossHealthScript health))
            health.SecondPhaseStarted += StartSecondPhase;
        else
            Debug.LogError("BossStateManager requires BossHealthScript.", this);
    }

    // Update is called once per frame
    void Update()
    {
        currentState.UpdateState(this);
    }

    void FixedUpdate()
    {
        currentState.FixedUpdateState(this);
    }

    public void SwitchState(BossBaseState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }

    public void CompleteIntro()
    {
        if (!IsIntroImmune)
            return;

        IsIntroImmune = false;
        currentAttackPhase = bossFirstPhase;
        if (animator != null)
        {
            animator.SetBool("FirstPhase", true);
            animator.SetTrigger("OnEnter");
        }
        SwitchState(bossFirstPhase);
    }

    private void StartSecondPhase()
    {
        currentAttackPhase = bossSecondPhase;
        if (animator != null)
            animator.SetBool("FirstPhase", false);

        if (currentState == bossRelocate)
            return;

        SwitchState(bossSecondPhase);
    }

    public void RegisterAttack()
    {
        bool isFirstPhase = currentAttackPhase == bossFirstPhase;
        int attacksToRelocate = isFirstPhase
            ? firstAttacksToRelocate
            : secondAttacksToRelocate;

        if (attacksToRelocate <= 0)
            return;

        if (isFirstPhase)
            firstAttacksSinceRelocate++;
        else
            secondAttacksSinceRelocate++;

        int attacksSinceRelocate = isFirstPhase
            ? firstAttacksSinceRelocate
            : secondAttacksSinceRelocate;

        if (attacksSinceRelocate < attacksToRelocate)
            return;

        if (isFirstPhase)
            firstAttacksSinceRelocate = 0;
        else
            secondAttacksSinceRelocate = 0;

        if (animator != null)
            animator.SetBool("isRelocating", true);

        SwitchState(bossRelocate);
    }

    public void FirstPhaseAttack()
    {
        GameObject prefab = projectilePrefab;
        if (prefab == null)
        {
            Debug.LogError("BossStateManager requires projectilePrefab.", this);
            return;
        }

        Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
        GameObject big = Instantiate(prefab, spawnPosition, Quaternion.identity);
        big.transform.localScale *= Mathf.Max(0.01f, bigProjectileScale);
        FireballScript fireball = big.GetComponent<FireballScript>();
        if (fireball == null)
        {
            Debug.LogError("Boss projectile prefab requires FireballScript.", big);
            Destroy(big);
            return;
        }

        Vector2 playerPosition = GetPlayerPosition();
        fireball.SetStats(playerPosition, bigProjectileSpeed, bigProjectileDamage, 0f);
        StartCoroutine(SplitFireball(big, spawnPosition));
    }

    private IEnumerator SplitFireball(GameObject big, Vector3 lastPosition)
    {
        float timer = 0f;
        while (timer < Mathf.Max(0.01f, splitDelay))
        {
            if (big != null)
                lastPosition = big.transform.position;
            timer += Time.deltaTime;
            yield return null;
        }

        if (big != null)
        {
            lastPosition = big.transform.position;
            Destroy(big);
        }

        GameObject prefab = smallProjectilePrefab != null ? smallProjectilePrefab : projectilePrefab;
        int count = Mathf.Max(1, amountOfSmallProjectiles);
        for (int i = 0; i < count; i++)
        {
            float angle = i * (360f / count);
            Vector2 direction = Quaternion.Euler(0f, 0f, angle) * Vector2.right;
            GameObject small = Instantiate(prefab, lastPosition, Quaternion.identity);
            small.transform.localScale *= Mathf.Max(0.01f, smallProjectileScale);
            FireballScript fireball = small.GetComponent<FireballScript>();
            if (fireball == null)
            {
                Debug.LogError("Boss small projectile prefab requires FireballScript.", small);
                Destroy(small);
                continue;
            }

            fireball.direction = direction;
            fireball.speed = speedOfSmallProjectiles;
            fireball.damage = smallProjectileDamage;
        }
    }

    public void SecondPhaseAttack()
    {
        GameObject prefab = wallProjectilePrefab != null ? wallProjectilePrefab : projectilePrefab;
        if (prefab == null)
        {
            Debug.LogError("BossStateManager requires wallProjectilePrefab or projectilePrefab.", this);
            return;
        }

        Vector2 player = GetPlayerPosition();
        Vector2 direction = GetCardinalDirection(player - (Vector2)transform.position);

        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        int count = Mathf.Max(1, wallProjectileCount);
        int size = Mathf.Clamp(holeSize, 1, count);
        HashSet<int> holes = GenerateHoles(count, size, Mathf.Max(1, holeCount));
        Vector2 wallCenter = (Vector2)transform.position + direction * wallDistance;

        for (int i = 0; i < count; i++)
        {
            if (holes.Contains(i))
                continue;

            float offset = (i - (count - 1) * 0.5f) * wallSpacing;
            Vector2 position = wallCenter + perpendicular * offset;
            GameObject projectile = Instantiate(prefab, position, Quaternion.identity);
            projectile.transform.localScale *= Mathf.Max(0.01f, wallProjectileScale);
            FireballScript fireball = projectile.GetComponent<FireballScript>();
            if (fireball == null)
            {
                Debug.LogError("Boss wall projectile prefab requires FireballScript.", projectile);
                Destroy(projectile);
                continue;
            }

            fireball.direction = direction;
            fireball.speed = wallProjectileSpeed;
            fireball.damage = wallProjectileDamage;
        }
    }

    private HashSet<int> GenerateHoles(int count, int size, int numberOfHoles)
    {
        HashSet<int> holes = new HashSet<int>();
        for (int hole = 0; hole < numberOfHoles; hole++)
        {
            int start = Random.Range(0, count - size + 1);
            for (int i = start; i < start + size; i++)
                holes.Add(i);
        }
        return holes;
    }

    private Vector2 GetCardinalDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            return direction.x >= 0f ? Vector2.right : Vector2.left;

        return direction.y >= 0f ? Vector2.up : Vector2.down;
    }

    private Vector2 GetPlayerPosition()
    {
        if (WaveManagerScript.Instance == null)
        {
            Debug.LogError("BossStateManager requires WaveManagerScript.Instance.", this);
            return transform.position;
        }
        return WaveManagerScript.Instance.GetPlayerPosition();
    }

    private void SpawnBarriers()
    {
        Barrier[] directions = { Barrier.Up, Barrier.Down, Barrier.Left, Barrier.Right };
        foreach (Barrier direction in directions)
        {
            if ((barrier_placements & direction) != 0)
                SpawnBarrier(direction);
        }
    }

    private void SpawnBarrier(Barrier placement)
    {
        if (barrierPrefab == null)
        {
            Debug.LogError("BossStateManager requires barrierPrefab.", this);
            return;
        }

        Vector3 position;
        Quaternion rotation;
        switch (placement)
        {
            case Barrier.Up:
                position = transform.position + Vector3.up * barrierOffset;
                rotation = Quaternion.Euler(0f, 0f, 180f);
                break;
            case Barrier.Down:
                position = transform.position + Vector3.down * barrierOffset;
                rotation = Quaternion.Euler(0f, 0f, 0f);
                break;
            case Barrier.Left:
                position = transform.position + Vector3.left * barrierOffset;
                rotation = Quaternion.Euler(0f, 0f, -90f);
                break;
            case Barrier.Right:
                position = transform.position + Vector3.right * barrierOffset;
                rotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            default:
                return;
        }

        spawnedBarriers[placement] = Instantiate(barrierPrefab, position, rotation, transform);
    }

    public bool HasBarrier(Barrier placement)
    {
        return (barrier_placements & placement) != 0 &&
            spawnedBarriers.ContainsKey(placement);
    }

    public void DamageBarrier(Barrier placement, float amount)
    {
        if (!HasBarrier(placement))
            return;

        if (!barrierHp.TryGetValue(placement, out float hp))
            hp = barrierMaxHp;

        hp -= amount;
        if (hp <= 0f)
        {
            barrier_placements &= ~placement;
            barrierHp.Remove(placement);
            if (spawnedBarriers.TryGetValue(placement, out GameObject barrier))
            {
                if (barrier != null)
                    Destroy(barrier);
                spawnedBarriers.Remove(placement);
            }
        }
        else
        {
            barrierHp[placement] = hp;
        }
    }

    public void DisableControl()
    {
        if (TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        if (TryGetComponent(out Collider2D collider))
            collider.enabled = false;
        enabled = false;
    }
}
