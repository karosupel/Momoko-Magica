using UnityEngine;

public class FireballScript : MonoBehaviour
{
    Rigidbody2D rb;
    public Vector2 direction;
    public float speed;
    public float damage;

    public float angle;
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
        if(collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            return;
    
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<HealthScript>()?.GetHit(damage);
            Destroy(gameObject);
        }
        Destroy(gameObject,5f); //niszczy po 5 sekundach, potem podmienic zeby sie niszczyl od scian rowniez, ale jeszcze nie mam scian oops
    }

    public void SetStats(Vector2 playerLocation, float speed, float damage, float angle)
    {
        this.speed = speed;
        this.damage = damage;
        this.angle = angle;
        direction = playerLocation - new Vector2(transform.position.x, transform.position.y);
        direction = Quaternion.Euler(0f, 0f, angle) * direction;
    }
}
