using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class DeckHolder : MonoBehaviour
{
	[SerializeField]
	private RectTransform cardLayout;

	[SerializeField]
	private RectTransform tempParent;

	[SerializeField]
	private CardWidget cardTemplate;

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI size;

	[SerializeField]
	private TextMeshProUGUI description;

	private readonly AssociationList<Card, CardWidget> _cards = new AssociationList<Card, CardWidget>();

	private const float DefaultScale = 0.8f;

	private const float HoveredScale = 0.9f;

	public int CardCount => _cards.Count;

	public void Clear()
	{
		cardLayout.DestroyChildren();
		_cards.Clear();
		size.text = "Cards.Size".LocalizeFormat(CardCount);
	}

	public CardWidget AddCardWidget(Card card, bool needShowing = true)
	{
		CardWidget cardWidget = Object.Instantiate(cardTemplate, cardLayout);
		cardWidget.Card = card;
		cardWidget.name = "Card:" + card.Name;
		if (needShowing)
		{
			cardWidget.gameObject.AddComponent<ShowingCard>().SetScale(0.8f, 0.9f);
		}
		_cards.Add(card, cardWidget);
		size.text = "Cards.Size".LocalizeFormat(CardCount);
		return cardWidget;
	}

	public void SetOrder(IEnumerable<Card> cardList)
	{
		Card key;
		CardWidget value;
		foreach (KeyValuePair<Card, CardWidget> card2 in _cards)
		{
			card2.Deconstruct(out key, out value);
			value.transform.SetParent(tempParent);
		}
		foreach (Card card3 in cardList)
		{
			foreach (KeyValuePair<Card, CardWidget> card4 in _cards)
			{
				card4.Deconstruct(out key, out value);
				Card card = key;
				CardWidget cardWidget = value;
				if (card == card3)
				{
					cardWidget.transform.SetParent(cardLayout);
				}
			}
		}
		foreach (KeyValuePair<Card, CardWidget> card5 in _cards)
		{
			card5.Deconstruct(out key, out value);
			CardWidget cardWidget2 = value;
			if (cardWidget2.transform.parent == tempParent)
			{
				cardWidget2.transform.SetParent(cardLayout);
			}
		}
	}

	public void OnLocaleChanged()
	{
		size.text = "Cards.Size".LocalizeFormat(CardCount);
	}

	public void SetTitle(string t, string d)
	{
		title.text = t;
		description.text = d;
	}

	public void RemoveCardsIfContains(IEnumerable<Card> cards)
	{
		Card card = null;
		CardWidget cardWidget = null;
		foreach (Card card4 in cards)
		{
			foreach (var (card3, cardWidget3) in _cards)
			{
				if (card3 == card4)
				{
					card = card3;
					cardWidget = cardWidget3;
					break;
				}
			}
		}
		if (card != null)
		{
			_cards.Remove(card);
			Object.Destroy(cardWidget.gameObject);
		}
	}
}
