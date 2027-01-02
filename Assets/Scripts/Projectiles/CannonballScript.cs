using UnityEngine;

public class CannonballScript : MonoBehaviour
{
    Rigidbody2D rb;
    public Vector2 direction;
    public float speed;
    public float damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
            return;

        BossHealthScript bossHealth =
            collision.GetComponentInParent<BossHealthScript>();
        if (bossHealth != null)
        {
            Vector2 hitDirection =
                (Vector2)transform.position - (Vector2)bossHealth.transform.position;
            bossHealth.GetHit(damage, new DamageInfo(hitDirection));
            Destroy(gameObject);
            return;
        }

        BarrierEnemyHealthScript barrierHealth =
            collision.GetComponentInParent<BarrierEnemyHealthScript>();
        if (barrierHealth != null)
        {
            Vector2 hitDirection =
                (Vector2)transform.position - (Vector2)barrierHealth.transform.position;
            barrierHealth.GetHit(damage, new DamageInfo(hitDirection));
            Destroy(gameObject);
            return;
        }
    
        if(collision.gameObject.layer == LayerMask.NameToLayer("Enemy") || collision.CompareTag("Boss"))
        {
            collision.gameObject.GetComponent<HealthScript>()?.GetHit(damage);
            Destroy(gameObject);
            return;
        }
        Destroy(gameObject,5f); //niszczy po 5 sekundach, potem podmienic zeby sie niszczyl od scian rowniez, ale jeszcze nie mam scian oops
    }

    public void SetStats(float speed, float damage, Vector2 direction)
    {
        this.speed = speed;
        this.damage = damage;
        this.direction = direction;
    }
}

