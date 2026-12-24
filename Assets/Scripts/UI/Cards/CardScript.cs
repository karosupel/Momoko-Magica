using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class CardScript : MonoBehaviour, IPointerClickHandler
{
    public int abilityIndex = 0; 
    //do ktorej abilitki sie odnosi, na razie do testów hard coded
    //a potem podmienić na sensowny system losowania ^
    public Action<int> UpgradeSelected;
    public void OnPointerClick(PointerEventData eventData)
    {
        UpgradeSelected?.Invoke(abilityIndex);
    }
}
