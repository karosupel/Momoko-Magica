using UnityEngine;

public class HealthScript : MonoBehaviour
{
    [SerializeField] private float maxHp = 100;
    [SerializeField] protected float currentHp;
    public float CurrentHp
    {
        get {return currentHp;} 
        set {currentHp = value;}
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHp = maxHp;
    }

    public virtual void GetHit(float amount)
    {
        currentHp -= amount;
        Debug.Log(gameObject.name + " currenthp: " + currentHp);
    }
}
