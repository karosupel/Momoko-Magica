using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WaveManagerScript : MonoBehaviour
{
    public static WaveManagerScript Instance {get; private set; }
    [SerializeField] GameObject player;
    [SerializeField] WaveDatabase waveDatabase;

    [SerializeField] float YstartPosition;
    [SerializeField] Camera mainCamera;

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
        StartCoroutine(SpawnWave());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector2 GetPlayerPosition()
    {
        return new Vector2(player.transform.position.x, player.transform.position.y);
    }

    private IEnumerator SpawnWave()
    {
        Wave wave = waveDatabase.waves[0];
        if(wave.isBigWave)
        {
            yield return StartCoroutine(wallsManager.MoveWalls(distanceFromCenter));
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
                Instantiate(enemiesToSpawnData.enemyPrefab, enemyPos, Quaternion.identity);
            }
        }
        yield return new WaitForSeconds(wave.spawningCooldown);
    }

    public void CameraZoom()
    {
        
    }

    public void CameraBackToNormal()
    {
        
    }
}
