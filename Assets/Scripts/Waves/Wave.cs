using System;
using UnityEngine;

[Serializable]
public class Line
{
    public float lineXposition;
    public float distanceBetween;
    public EnemiesToSpawnData[] EnemiesToSpawnData;
}

[Serializable]
public class EnemiesToSpawnData
{
    public int numberInLine;
    public GameObject enemyPrefab;
}

[CreateAssetMenu(
    fileName = "Wave",
    menuName = "Waves/WaveData"
)]
public class Wave : ScriptableObject
{
    private int id;
    public int ID {get{return id;}}
    public Line[] lines;
    public bool isBigWave;
    public float spawningCooldown;
    public int maxNumberOfPlaces; //maks numer przeciwników jakie może być na linii w tej falii
    public bool NeedCameraZoom;
    public float CameraZoomAmount; //later write this as a custom editor !!!
    public Sprite waveCounterSprite;
}
