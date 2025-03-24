using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class FastDeckViewer : MonoBehaviour
{
	[SerializeField]
	private List<CardInFastView> widgets;

	public int ShowCount { get; set; }

	public int MaxCount => 6;

	private void Awake()
	{
		Hide();
	}

	public void Show(IEnumerable<Card> cards)
	{
		List<FastViewCard> list = FastViewCard.CardsToFastViewCards(cards);
		if (list.Count > MaxCount)
		{
			list = list.Take(MaxCount).ToList();
			Debug.LogWarning($"Can't show more than {MaxCount} cards in fast deck viewer.");
		}
		ShowCount = list.Count;
		int showCount = ShowCount;
		if (showCount >= 4)
		{
			switch (showCount)
			{
			case 4:
				transform.localScale = new Vector3(1.5f, 1.5f, 1f);
				break;
			case 5:
				transform.localScale = new Vector3(1.2f, 1.2f, 1f);
				break;
			case 6:
				transform.localScale = Vector3.one;
				break;
			}
		}
		else
		{
			transform.localScale = new Vector3(1.6f, 1.6f, 1f);
		}
		foreach (var (num, cardInFastView) in widgets.WithIndices())
		{
			if (num < ShowCount)
			{
				FastViewCard fastViewCard = list[num];
				cardInFastView.SetCard(fastViewCard.Card, fastViewCard.Count, fastViewCard.IsOthers);
			}
			cardInFastView.gameObject.SetActive(num < ShowCount);
		}
	}

	public void Hide()
	{
		foreach (CardInFastView widget in widgets)
		{
			widget.gameObject.SetActive(value: false);
		}
	}
}
