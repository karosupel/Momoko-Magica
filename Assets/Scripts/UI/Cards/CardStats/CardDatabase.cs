using UnityEngine;

[CreateAssetMenu(fileName = "Card Database", menuName = "Cards/Card Database")]
public class CardDatabase : ScriptableObject
{
    [Header("Available cards")]
    public BaseCards[] baseCards;
    public MeteorCards[] meteorCards;
    public TiaraCards[] tiaraCards;
    public WhirlCards[] whirlCards;
}
