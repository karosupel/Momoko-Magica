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
    [SerializeField] float speed;

    private void Start()
    {
        StartCoroutine(ShootLoop());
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
}