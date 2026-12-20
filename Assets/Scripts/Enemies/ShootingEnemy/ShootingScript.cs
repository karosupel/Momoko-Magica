using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ShootingScript : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float shotInterval = 2f;

    [Header("Projectiles Parameters")]

    [SerializeField] private int numberOfProjectiles;
    [SerializeField] float damage;
    [SerializeField] float speed = 5f;

    private void Start()
    {
        if (speed <= 0f)
        {
            Debug.LogError("Shooting projectile speed must be greater than zero.", this);
            return;
        }
    }

    private IEnumerator ShootLoop()
    {
        while (true)
        {
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            projectile.GetComponent<FireballScript>().SetStats(WaveManagerScript.Instance.GetPlayerPosition(), speed, damage);
            yield return new WaitForSeconds(shotInterval);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("ShootTrigger"))
        {
            StartCoroutine(ShootLoop());
        }
    }

    
}