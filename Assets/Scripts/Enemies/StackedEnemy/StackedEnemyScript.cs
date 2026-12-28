using System;
using UnityEngine;

public class StackedEnemyScript : MonoBehaviour
{
    public GameObject down_enemyPrefab;
    public GameObject up_enemyPrefab;
    [SerializeField] Vector3 up_enemy_offset = new Vector3(0f,1f,1f); //remember to put z here! important!
    GameObject down_enemy;
    GameObject up_enemy;

    EnemyHealthScript enemyHealthScript;
    EnemyStateManager enemyStateManager;

    public event Action<Vector3> Died;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        down_enemy = Instantiate(down_enemyPrefab,transform.position,Quaternion.identity,this.transform);
        enemyHealthScript = down_enemy.GetComponent<EnemyHealthScript>();
        enemyStateManager = down_enemy.GetComponent<EnemyStateManager>();
        enemyHealthScript.Died += Fall;
        up_enemy = Instantiate(up_enemyPrefab,transform.position + up_enemy_offset,Quaternion.identity,down_enemy.transform);
        DisableComponentsOnStart(up_enemy);
    }

    void FixedUpdate()
    {
        
    }

    void Fall()
    {
        //tutaj dodać kiedyś animację, jak zrobię
        Vector3 enemyPos = down_enemy.transform.position;
        EnemyBaseState pastState = enemyStateManager.CurrentState;
        enemyHealthScript.Died -= Fall;

        GameObject promotedEnemy = up_enemy;
        promotedEnemy.transform.SetParent(transform, true);
        promotedEnemy.transform.position = enemyPos;
        down_enemy = promotedEnemy;
        up_enemy = null;

        EnableComponentsOnFall(down_enemy, enemyStateManager.HasPassedEnemyTrigger);
        enemyStateManager.CurrentState = pastState;

        if (enemyStateManager is ShootingEnemyStateManager shootingEnemy)
            shootingEnemy.SetTopStacked(true);
    }

    void DisableComponentsOnStart(GameObject enemy)
    {
        enemy.GetComponent<Rigidbody2D>().simulated = false;
        enemy.GetComponent<Collider2D>().enabled = false;
        enemy.GetComponent<EnemyStateManager>().enabled = false;
    }

    void EnableComponentsOnFall(GameObject enemy, bool hasPassedEnemyTrigger)
    {
        enemy.GetComponent<Rigidbody2D>().simulated = true;
        enemy.GetComponent<Collider2D>().enabled = true;
        enemy.GetComponent<EnemyStateManager>().enabled = true;
        enemy.GetComponent<EnemyStateManager>().SetHasPassedEnemyTrigger(hasPassedEnemyTrigger);
        enemyHealthScript = enemy.GetComponent<EnemyHealthScript>();
        enemyHealthScript.Died += DestroyStack;
        enemyStateManager = enemy.GetComponent<EnemyStateManager>();
    }

    void DestroyStack()
    {
        Died?.Invoke(down_enemy.transform.position);
        Destroy(gameObject);
    }
}
