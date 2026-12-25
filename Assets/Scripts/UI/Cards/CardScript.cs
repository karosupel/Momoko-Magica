using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

public class CardScript : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    public UpgradeOffer Offer { get; private set; }
    public Action<UpgradeOffer> UpgradeSelected;

    private void Awake()
    {
        if (titleText == null || descriptionText == null)
        {
            TextMeshProUGUI[] textFields =
                GetComponentsInChildren<TextMeshProUGUI>(true);

            foreach (TextMeshProUGUI textField in textFields)
            {
                if (titleText == null &&
                    textField.name.ToLower().Contains("title"))
                    titleText = textField;
                else if (descriptionText == null &&
                    textField.name.ToLower().Contains("description"))
                    descriptionText = textField;
            }

            if (textFields.Length > 0)
            {
                if (titleText == null)
                    titleText = textFields[0];
                if (descriptionText == null && textFields.Length > 1)
                    descriptionText = textFields[1];
            }
        }
    }

    public void SetOffer(UpgradeOffer offer)
    {
        Offer = offer;

        if (titleText != null)
            titleText.text = offer == null ? string.Empty : offer.Title;

        if (descriptionText != null)
            descriptionText.text = offer == null ? string.Empty : offer.Description;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Offer != null)
            UpgradeSelected?.Invoke(Offer);
    }
}
