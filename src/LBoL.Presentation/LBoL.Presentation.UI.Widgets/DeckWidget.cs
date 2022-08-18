using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class DeckWidget : MonoBehaviour
{
	[SerializeField]
	private RectTransform cardLayout;

	[SerializeField]
	private CardWidget cardTemplate;

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI size;

	[SerializeField]
	private TextMeshProUGUI description;

	private readonly List<CardWidget> _cards = new List<CardWidget>();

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
		_cards.Add(cardWidget);
		size.text = "Cards.Size".LocalizeFormat(CardCount);
		return cardWidget;
	}

	public void AddCardWidget(IEnumerable<Card> cards, bool needShowing = true)
	{
		foreach (Card card in cards)
		{
			CardWidget cardWidget = Object.Instantiate(cardTemplate, cardLayout);
			cardWidget.Card = card;
			cardWidget.name = "Card:" + card.Name;
			if (needShowing)
			{
				cardWidget.gameObject.AddComponent<ShowingCard>().SetScale(0.8f, 0.9f);
			}
			_cards.Add(cardWidget);
		}
		size.text = "Cards.Size".LocalizeFormat(CardCount);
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

	public void Init()
	{
		Clear();
	}

	public void RemoveCardsIfContains(IEnumerable<Card> cards)
	{
		foreach (Card card in cards)
		{
			int num = _cards.FindIndex((CardWidget w) => w.Card == card);
			if (num >= 0)
			{
				Object.Destroy(_cards[num].gameObject);
				_cards.RemoveAt(num);
			}
		}
	}
}
