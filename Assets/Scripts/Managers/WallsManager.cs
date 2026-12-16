using System.Collections;
using UnityEngine;

public class WallsManager : MonoBehaviour
{
    public Transform center;
    public Transform wall_1;
    public Transform wall_2;
    Rigidbody2D wall_1_rb;
    Rigidbody2D wall_2_rb;
    public float wallSpeed = 2f;

    void Awake()
    {
        center = transform.GetChild(0);
        wall_1 = transform.GetChild(1);
        wall_2 = transform.GetChild(2);

        wall_1_rb = wall_1.gameObject.GetComponent<Rigidbody2D>();
        wall_2_rb = wall_2.gameObject.GetComponent<Rigidbody2D>();
    }

    public IEnumerator MoveWalls(float distance)
    {
        float currentDistance = center.position.x - wall_1.position.x;
        wall_2.position = new Vector2(center.position.x + currentDistance, wall_2.position.y);
        while(currentDistance <= distance)
        {
            wall_1_rb.linearVelocity = Vector2.left * wallSpeed;
            wall_2_rb.linearVelocity = Vector2.right * wallSpeed;
            yield return new WaitForFixedUpdate();
            currentDistance = center.position.x - wall_1.position.x;
        }
        wall_1_rb.linearVelocity = Vector2.zero;
        wall_2_rb.linearVelocity = Vector2.zero;
    }
}
