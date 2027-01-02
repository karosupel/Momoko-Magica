using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CannonScript : MonoBehaviour
{
    //stats:
    [SerializeField] float speed;
    [SerializeField] GameObject bulletPrefab;
    public Transform firePoint;
    private float duration;
    [SerializeField] float damage;
    private float timeToTilt;
    [SerializeField] float timeToFire;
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
        if (WaveManagerScript.Instance == null)
            return null;

        GameObject closestEnemy = null;
        List<GameObject> activeEnemies = WaveManagerScript.Instance.ActiveEnemies;
        float closestDistance = Mathf.Infinity;
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy == null)
                continue;

            Vector2 enemyPosition = GetEnemyPosition(enemy);
            float distance = Vector2.Distance(transform.position, enemyPosition);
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
            GameObject target = GetClosestEnemy();
            while (target != null)
            {
                TiltToEnemy(target, 0.5f);
                yield return new WaitForSeconds(0.5f);
                GameObject closestEnemy = GetClosestEnemy();
                if (closestEnemy == target)
                    break;

                target = closestEnemy;
            }
            if (target == null)
                continue;

            if (bulletPrefab == null)
            {
                Debug.LogError("CannonScript requires bulletPrefab.", this);
                yield break;
            }
            if (firePoint == null)
            {
                Debug.LogError("CannonScript requires firePoint.", this);
                yield break;
            }

            GameObject cannonBall = Instantiate(bulletPrefab,firePoint.position,Quaternion.identity);
            CannonballScript cannonballScript = cannonBall.GetComponent<CannonballScript>();
            if (cannonballScript == null)
            {
                Debug.LogError("Cannon bullet prefab requires CannonballScript.", cannonBall);
                Destroy(cannonBall);
                yield break;
            }

            Vector2 direction = CalculateInterceptDirection(target, speed);
            cannonballScript.SetStats(speed, damage, direction);
            yield return new WaitForSeconds(timeToFire);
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
            transform.rotation = GetLookRotation(GetEnemyPosition(enemy));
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
            Quaternion targetRotation = GetLookRotation(GetEnemyPosition(enemy));
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, progress);
            yield return null;
        }

        if (enemy != null)
            transform.rotation = GetLookRotation(GetEnemyPosition(enemy));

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

    private Vector2 CalculateInterceptDirection(GameObject enemy, float projectileSpeed)
    {
        Vector2 cannonPosition = transform.position;
        Vector2 targetPosition = GetEnemyPosition(enemy);
        Vector2 targetVelocity = GetEnemyVelocity(enemy);
        Vector2 relativePosition = targetPosition - cannonPosition;

        if (projectileSpeed <= 0f)
            return relativePosition.normalized;

        float a = Vector2.Dot(targetVelocity, targetVelocity) - projectileSpeed * projectileSpeed;
        float b = 2f * Vector2.Dot(relativePosition, targetVelocity);
        float c = Vector2.Dot(relativePosition, relativePosition);
        float discriminant = b * b - 4f * a * c;
        float interceptionTime = -1f;

        if (Mathf.Abs(a) < Mathf.Epsilon)
        {
            if (Mathf.Abs(b) > Mathf.Epsilon)
                interceptionTime = -c / b;
        }
        else if (discriminant >= 0f)
        {
            float squareRoot = Mathf.Sqrt(discriminant);
            float root1 = (-b - squareRoot) / (2f * a);
            float root2 = (-b + squareRoot) / (2f * a);
            if (root1 > 0f && (root2 <= 0f || root1 < root2))
                interceptionTime = root1;
            else if (root2 > 0f)
                interceptionTime = root2;
        }

        if (interceptionTime <= 0f)
            return relativePosition.normalized;

        Vector2 predictedPosition = targetPosition + targetVelocity * interceptionTime;
        return (predictedPosition - cannonPosition).normalized;
    }

    private Vector2 GetEnemyPosition(GameObject enemy)
    {
        if (enemy.TryGetComponent(out EnemyStateManager _)
            || enemy.TryGetComponent(out BossStateManager _))
            return enemy.transform.position;

        foreach (EnemyStateManager enemyState in enemy.GetComponentsInChildren<EnemyStateManager>(true))
        {
            if (enemyState.enabled && enemyState.gameObject.activeInHierarchy)
                return enemyState.transform.position;
        }

        return enemy.transform.position;
    }

    private Vector2 GetEnemyVelocity(GameObject enemy)
    {
        if (enemy.TryGetComponent(out Rigidbody2D directRigidbody)
            && directRigidbody.simulated)
            return directRigidbody.linearVelocity;

        foreach (Rigidbody2D rigidbody in enemy.GetComponentsInChildren<Rigidbody2D>(true))
        {
            if (rigidbody.simulated && rigidbody.gameObject.activeInHierarchy)
                return rigidbody.linearVelocity;
        }

        return Vector2.zero;
    }
}
