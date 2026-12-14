using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WaveManagerScript : MonoBehaviour
{
    public static WaveManagerScript Instance {get; private set; }
    [SerializeField] GameObject player;
    [SerializeField] WaveDatabase waveDatabase;

    [SerializeField] float YstartPosition;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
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
        for(int i=0; i<wave.maxNumberOfPlaces; i++)
        {
            foreach (Line line in wave.lines)
            {
                EnemiesToSpawnData enemiesToSpawnData = line.EnemiesToSpawnData[i];
                if(enemiesToSpawnData.numberInLine == i)
                {
                    Vector3 enemyPos = new Vector3(line.lineXposition, YstartPosition + line.distanceBetween * i, 0f);
                    Instantiate(enemiesToSpawnData.enemyPrefab,enemyPos,Quaternion.identity);
                }
            }
        }
        yield return new WaitForSeconds(wave.spawningCooldown);
    }
}
