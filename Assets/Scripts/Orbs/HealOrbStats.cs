using UnityEngine;

[CreateAssetMenu(
    menuName = "Orbs/HealOrb"
)]
public class HealOrbStats : ScriptableObject
{
    public float healAmount;
    public float spawnRate;
}
