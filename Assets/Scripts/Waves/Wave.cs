using System;
using UnityEngine;

[Serializable]
public class Line
{
    public int lineNumber;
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
    public int maxNumberOfPlaces; //maximum number of places that the loop has to go through
}
