using UnityEngine;

public class HealthScript : MonoBehaviour
{
    [SerializeField] protected float maxHp = 100;
    [SerializeField] protected float currentHp;
    public float CurrentHp
    {
        get {return currentHp;} 
        set {currentHp = value;}
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        currentHp = maxHp;
    }

    public virtual void GetHit(float amount)
    {
        
    }
}
