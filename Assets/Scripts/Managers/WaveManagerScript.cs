using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class WaveManagerScript : MonoBehaviour
{
    public static WaveManagerScript Instance {get; private set; }
    [SerializeField] GameObject player;
    [SerializeField] WaveDatabase waveDatabase;

    [SerializeField] float YstartPosition;
    [SerializeField] Camera mainCamera;
    private readonly List<GameObject> activeEnemies = new List<GameObject>();

    [Header("Walls")]
    [SerializeField] GameObject walls;
    WallsManager wallsManager;
    [SerializeField] float distanceFromCenter;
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
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        float? zoomAmount = wave.NeedCameraZoom ? wave.CameraZoomAmount : (float?)null;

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
                activeEnemies.Add(enemy);
            }
        }
        yield return new WaitForSeconds(wave.spawningCooldown);
    }

    bool CheckIfActiveEnemies(List<GameObject> enemies)
    {
        enemies.RemoveAll(enemy => enemy == null);
        return enemies.Count == 0;
    }

}
