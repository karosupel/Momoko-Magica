using UnityEngine;

public class Wave
{
    private int id;
    public int ID {get{return id;}}
    int numberOfLines;
    Line[] lines;

    public bool isBigWave;
}

public struct Line
{
    public int id;
    public int numberOfEnemyInLines;
}

public class WaveManagerScript : MonoBehaviour
{
    public static WaveManagerScript Instance {get; private set; }
    [SerializeField] GameObject player;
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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector2 GetPlayerPosition()
    {
        return new Vector2(player.transform.position.x, player.transform.position.y);
    }
}
