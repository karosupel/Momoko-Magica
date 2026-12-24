using UnityEngine;

[CreateAssetMenu(
    fileName = "Wave",
    menuName = "Waves/WaveDatabase"
)]
public class WaveDatabase : ScriptableObject
{
    public Wave[] waves;
}
