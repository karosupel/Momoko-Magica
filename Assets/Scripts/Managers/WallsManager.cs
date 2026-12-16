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

    [SerializeField] Camera mainCamera;

    void Awake()
    {
        center = transform.GetChild(0);
        wall_1 = transform.GetChild(1);
        wall_2 = transform.GetChild(2);

        wall_1_rb = wall_1.gameObject.GetComponent<Rigidbody2D>();
        wall_2_rb = wall_2.gameObject.GetComponent<Rigidbody2D>();
    }

    public IEnumerator MoveWalls(float distance, float? zoomAmount=null, float zoomSpeed=1f)
    {
        float currentDistance = center.position.x - wall_1.position.x;
        wall_2.position = new Vector2(center.position.x + currentDistance, wall_2.position.y);
        Coroutine zoomCoroutine = null;
        if (zoomAmount.HasValue)
        {
            zoomCoroutine = StartCoroutine(CameraZoom(zoomAmount.Value, zoomSpeed));
        }

        while(currentDistance <= distance)
        {
            wall_1_rb.linearVelocity = Vector2.left * wallSpeed;
            wall_2_rb.linearVelocity = Vector2.right * wallSpeed;
            yield return new WaitForFixedUpdate();
            currentDistance = center.position.x - wall_1.position.x;
        }
        wall_1_rb.linearVelocity = Vector2.zero;
        wall_2_rb.linearVelocity = Vector2.zero;

        if (zoomCoroutine != null)
        {
            yield return zoomCoroutine;
        }
    }

    public IEnumerator CameraZoom(float zoomAmount, float zoomSpeed=1f)
    {
        if (mainCamera == null)
        {
            Debug.LogError("Main camera is not assigned.", this);
            yield break;
        }

        if (zoomSpeed <= 0f)
        {
            Debug.LogError("Camera zoom speed must be greater than zero.", this);
            yield break;
        }

        float targetSize = mainCamera.orthographicSize + zoomAmount;
        while (!Mathf.Approximately(mainCamera.orthographicSize, targetSize))
        {
            mainCamera.orthographicSize = Mathf.MoveTowards(
                mainCamera.orthographicSize,
                targetSize,
                zoomSpeed * Time.deltaTime);
            yield return null;
        }

        mainCamera.orthographicSize = targetSize;
    }

    public void CameraBackToNormal()
    {

    }
}
