using UnityEngine;

public class TiaraScript : MonoBehaviour
{
    public Vector2 direction;
    public bool comeBack;
    public float speed;

    private float damage;

    private Rigidbody2D rb;
    private Transform returnTarget;
    private float range;
    private float returnSpeed;
    private float distanceTravelled;
    private Vector2 previousPosition;
    private float stunDuration;
    private int remainingRicochets;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    public void SetStats(
        Transform player,
        Vector2 targetPosition,
        float distance,
        float startSpeed,
        float damage,
        float stunDuration,
        float angleDegrees = 0f,
        int ricochetCount = 0)
    {
        this.damage = damage;

        if (player == null)
        {
            Debug.LogError("Tiara requires a player target.", this);
            Destroy(gameObject);
            return;
        }

        if (startSpeed <= 0f)
        {
            Debug.LogError("Tiara speed must be greater than zero.", this);
            Destroy(gameObject);
            return;
        }

        returnTarget = player;
        direction = targetPosition - rb.position;
        direction = Quaternion.Euler(0f, 0f, angleDegrees) * direction;
        range = Mathf.Max(0f, distance);
        speed = startSpeed;
        returnSpeed = startSpeed * 1.5f;
        distanceTravelled = 0f;
        previousPosition = rb.position;
        comeBack = false;
        this.stunDuration = stunDuration;
        remainingRicochets = Mathf.Max(0, ricochetCount);
    }

    void FixedUpdate()
    {
        if (returnTarget == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 position = rb.position;
        if (!comeBack)
        {
            distanceTravelled += Vector2.Distance(position, previousPosition);

            Vector2 toPlayer = (Vector2)returnTarget.position - position;
            if (direction.sqrMagnitude <= 0.0001f || distanceTravelled + toPlayer.magnitude >= range)
                comeBack = true;
        }

        previousPosition = position;

        if (comeBack)
        {
            Vector2 toPlayer = (Vector2)returnTarget.position - position;
            if (toPlayer.sqrMagnitude <= 0.01f)
            {
                rb.linearVelocity = Vector2.zero;
                Destroy(gameObject);
                return;
            }

            rb.linearVelocity = toPlayer.normalized * returnSpeed;
        }
        else
        {
            rb.linearVelocity = direction.normalized * speed;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && comeBack)
            Destroy(gameObject);
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Vector2 hitDirection = (Vector2)transform.position - (Vector2)collision.transform.position;
            collision.GetComponent<HealthScript>()?.GetHit(damage, new DamageInfo(hitDirection));
            collision.GetComponent<EnemyStateManager>()?.Stun(stunDuration);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (remainingRicochets <= 0)
            return;

        bool isWall =
            collision.gameObject.CompareTag("Wall") ||
            collision.gameObject.layer == LayerMask.NameToLayer("Wall") ||
            collision.gameObject.layer == LayerMask.NameToLayer("Ground");

        if (!isWall || collision.contactCount == 0)
            return;

        Vector2 normal = collision.GetContact(0).normal;
        direction = Vector2.Reflect(direction.normalized, normal);
        rb.linearVelocity = direction.normalized * speed;
        remainingRicochets--;
    }
}
