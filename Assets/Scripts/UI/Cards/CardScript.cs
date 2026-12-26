using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

public class CardScript : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Image iconImage;

    public CardStats Card { get; private set; }
    public Action<CardStats> CardSelected;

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

    public void SetCard(CardStats card)
    {
        Card = card;

        if (titleText != null)
            titleText.text = card == null ? string.Empty : card.cardName;

        if (descriptionText != null)
            descriptionText.text = card == null ? string.Empty : card.description;

        if (iconImage != null)
            iconImage.sprite = card == null ? null : card.icon;

        gameObject.SetActive(card != null);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Card != null)
            CardSelected?.Invoke(Card);
    }
}
