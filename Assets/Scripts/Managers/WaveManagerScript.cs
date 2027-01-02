using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class WaveManagerScript : MonoBehaviour
{
    public static WaveManagerScript Instance {get; private set; }
    [SerializeField] GameObject player;
    [SerializeField] WaveDatabase waveDatabase;

    [SerializeField] float YstartPosition;
    [SerializeField] Camera mainCamera;
    private readonly List<GameObject> activeEnemies = new List<GameObject>();
    public List<GameObject> ActiveEnemies => activeEnemies;

    [SerializeField] Image waveCounterUI;
    [SerializeField] int waveCounter = 0;
    [SerializeField] GameObject DayOverPanel;
    public event Action OnDayOver;

    [Header("Walls")]
    [SerializeField] public GameObject walls;
    WallsManager wallsManager;
    [SerializeField] float distanceFromCenter;

    [Header("Orbs")]
    [SerializeField] List<GameObject> orbs;
    private float spawnRate; //prawdopodobieństwo (0-1)
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        wallsManager = walls.GetComponent<WallsManager>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DayOverPanel.SetActive(false);
        StartCoroutine(SpawningLoop());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector2 GetPlayerPosition()
    {
        return new Vector2(player.transform.position.x, player.transform.position.y);
    }

    private IEnumerator SpawningLoop()
    {
        foreach(Wave wave in waveDatabase.waves)
        {
            yield return StartCoroutine(SpawnWave(wave));
            yield return new WaitUntil(() => CheckIfActiveEnemies(activeEnemies));
        }
        if (waveCounter == waveDatabase.waves.Count())
        {
            Time.timeScale = 0f;
            DayOverPanel.SetActive(true);
            OnDayOver?.Invoke();
        }
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        float? zoomAmount = wave.NeedCameraZoom ? wave.CameraZoomAmount : (float?)null;
        waveCounterUI.sprite = wave.waveCounterSprite;

        if(wave.isBigWave)
        {
            yield return StartCoroutine(wallsManager.MoveWalls(distanceFromCenter, zoomAmount));
        }

        foreach (Line line in wave.lines)
        {
            if (line.EnemiesToSpawnData == null)
            {
                continue;
            }

            foreach (EnemiesToSpawnData enemiesToSpawnData in line.EnemiesToSpawnData)
            {
                if (enemiesToSpawnData == null)
                {
                    continue;
                }

                int positionInLine = enemiesToSpawnData.numberInLine;
                if (positionInLine < 0 || positionInLine >= wave.maxNumberOfPlaces)
                {
                    Debug.LogWarning($"Enemy position {positionInLine} is outside the configured wave range.", this);
                    continue;
                }

                Vector3 enemyPos = new Vector3(
                    line.lineXposition,
                    YstartPosition + line.distanceBetween * positionInLine,
                    0f);
                GameObject enemy = Instantiate(enemiesToSpawnData.enemyPrefab, enemyPos, Quaternion.identity);
                if (enemy.TryGetComponent(out StackedEnemyScript stackedEnemy))
                {
                    stackedEnemy.Died += SpawnOrb;
                }
                else if (enemy.TryGetComponent(out EnemyHealthScript enemyHealth))
                {
                    enemyHealth.Died += () => SpawnOrb(enemy.transform.position);
                }
                else
                {
                    Debug.LogError($"Spawned enemy '{enemy.name}' has no death event component.", enemy);
                }
                activeEnemies.Add(enemy);
            }
        }
        waveCounter++;
        yield return new WaitForSeconds(wave.spawningCooldown);
    }

    bool CheckIfActiveEnemies(List<GameObject> enemies)
    {
        enemies.RemoveAll(enemy => enemy == null);
        return enemies.Count == 0;
    }

    void SpawnOrb(Vector3 position)
    {
        if (orbs == null || orbs.Count == 0)
        {
            Debug.LogError("No orb prefabs are configured in WaveManagerScript.", this);
            return;
        }

        GameObject orbPrefab = orbs[UnityEngine.Random.Range(0, orbs.Count)];
        spawnRate = orbPrefab.GetComponent<PickableScript>().SpawnRate;
        if (spawnRate <= 0f || (spawnRate < 1f && UnityEngine.Random.value >= spawnRate))
        {
            return;
        }
        if (orbPrefab == null)
        {
            Debug.LogError("The selected orb prefab is not assigned.", this);
            return;
        }

        Instantiate(orbPrefab, position, Quaternion.identity);
    }



}
