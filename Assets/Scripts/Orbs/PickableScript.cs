using UnityEngine;

public class PickableScript : MonoBehaviour
{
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
