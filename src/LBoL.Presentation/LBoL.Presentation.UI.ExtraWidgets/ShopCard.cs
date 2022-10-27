using DG.Tweening;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class ShopCard : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Transform content;

	[SerializeField]
	private Image soldOut;

	[SerializeField]
	private Image discount;

	[SerializeField]
	private CardWidget cardWidget;

	[SerializeField]
	private TextMeshProUGUI price;

	private const float NormalScale = 1f;

	private const float HoverScale = 1.2f;

	public ShopPanel ShopPanel { get; set; }

	public int Index { get; set; }

	public Card Card => cardWidget.Card;

	private bool Active { get; set; }

	private bool CanAfford { get; set; }

	public RectTransform CardRectTransform => (RectTransform)cardWidget.transform;

	public void SetCard(Card cardContent, int cardPrice, bool canAfford, bool isDiscounted = false)
	{
		cardWidget.Card = cardContent;
		SetPrice(cardPrice, canAfford, isDiscounted);
		Active = true;
		discount.gameObject.SetActive(isDiscounted);
		content.gameObject.SetActive(value: true);
		content.localScale = new Vector3(1f, 1f, 1f);
	}

	public void SetPrice(int cardPrice, bool canAfford, bool isDiscounted = false)
	{
		price.text = cardPrice.ToString();
		CanAfford = canAfford;
		if (canAfford & isDiscounted)
		{
			price.color = ShopPanel.Discount;
		}
		else
		{
			price.color = (CanAfford ? ShopPanel.EnoughColor : ShopPanel.NotEnoughColor);
		}
	}

	public void Close()
	{
		Active = false;
		content.gameObject.SetActive(value: false);
		soldOut.DOFade(1f, 0.4f).From(0f);
		soldOut.transform.DOScale(1f, 0.4f).From(1.2f);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Active)
		{
			content.DOScale(1.2f, 0.2f);
			cardWidget.ShowTooltip();
			AudioManager.Card();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		content.DOScale(1f, 0.2f);
		cardWidget.HideTooltip();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!Active || ShopPanel.LockedByInteractionMinimized)
		{
			return;
		}
		switch (eventData.button)
		{
		case PointerEventData.InputButton.Right:
			AudioManager.Card(3);
			UiManager.GetPanel<CardDetailPanel>().Show(new CardDetailPayload(cardWidget.GetComponent<RectTransform>(), cardWidget.Card));
			break;
		case PointerEventData.InputButton.Left:
			if (CanAfford)
			{
				ShopPanel.BuyCard(Index);
				AudioManager.PlayUi("Bought");
			}
			else
			{
				ShopPanel.QuoteCantAfford();
				AudioManager.PlayUi("NoMoney");
			}
			break;
		}
	}

	public CardWidget CloneCardWidget(Transform parent = null)
	{
		CardWidget cardWidget = Object.Instantiate(this.cardWidget, transform);
		cardWidget.Card = Card;
		if (parent != null)
		{
			cardWidget.transform.SetParent(parent);
		}
		return cardWidget;
	}
}
