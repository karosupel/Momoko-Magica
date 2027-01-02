using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CannonScript : MonoBehaviour
{
    //stats:
    private float speed;
    private GameObject bulletPrefab;
    private float duration;
    private float timeToTilt;
    private float timeToFire;
    private Coroutine tiltCoroutine;
    [SerializeField] private float forwardAngleOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Fire());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject GetClosestEnemy()
    {
        GameObject closestEnemy = null;
        List<GameObject> activeEnemies = WaveManagerScript.Instance.ActiveEnemies;
        float closestDistance = Mathf.Infinity;
        if(activeEnemies.Count == 0)
            return null;
        foreach (GameObject enemy in activeEnemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }
        return closestEnemy;
    }

    public IEnumerator Fire()
    {
        while(true)
        {
            yield return new WaitUntil(
            () => WaveManagerScript.Instance != null &&
                GetClosestEnemy() != null
            );
            TiltToClosestEnemy(0.5f);
            yield return new WaitForSeconds(2f);
        }
    }

    public void TiltToEnemy(GameObject enemy, float timeToTilt)
    {
        if (enemy == null)
            return;

        if (tiltCoroutine != null)
        {
            StopCoroutine(tiltCoroutine);
            tiltCoroutine = null;
        }

        if (timeToTilt <= 0f)
        {
            transform.rotation = GetLookRotation(enemy.transform.position);
            return;
        }

        tiltCoroutine = StartCoroutine(TiltToEnemyCoroutine(enemy, timeToTilt));
    }

    public void TiltToClosestEnemy(float timeToTilt)
    {
        GameObject closestEnemy = GetClosestEnemy();
        if (closestEnemy != null)
            TiltToEnemy(closestEnemy, timeToTilt);
    }

    private IEnumerator TiltToEnemyCoroutine(GameObject enemy, float timeToTilt)
    {
        Quaternion startRotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z);
        float elapsedTime = 0f;

        while (enemy != null && elapsedTime < timeToTilt)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / timeToTilt);
            Quaternion targetRotation = GetLookRotation(enemy.transform.position);
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, progress);
            yield return null;
        }

        if (enemy != null)
            transform.rotation = GetLookRotation(enemy.transform.position);

        tiltCoroutine = null;
    }

    private Quaternion GetLookRotation(Vector3 targetPosition)
    {
        Vector2 direction = targetPosition - transform.position;
        if (direction.sqrMagnitude < Mathf.Epsilon)
            return transform.rotation;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return Quaternion.Euler(0f, 0f, angle - forwardAngleOffset);
    }
}
