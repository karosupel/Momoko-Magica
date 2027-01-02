using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class AbilityDisplayScript : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI key;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetIcon(Sprite new_icon)
    {
        icon.sprite = new_icon;
    }

    public void DisplayKey(int key_number)
    {
        key.text = key_number.ToString();
    }

    public void SetIconAndKey(Sprite new_icon, int key_number)
    {
        SetIcon(new_icon);
        DisplayKey(key_number);
    }

    public void SetCooldownProgress(float progress)
    {
        icon.fillAmount = Mathf.Clamp01(progress);
    }
}
