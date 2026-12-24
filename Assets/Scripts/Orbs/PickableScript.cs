using UnityEngine;

public class PickableScript : MonoBehaviour
{
    public virtual float SpawnRate => 0f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            PickUp(collision.gameObject);
        }
    }

    public virtual void PickUp(GameObject player)
    {
        
    }
}
