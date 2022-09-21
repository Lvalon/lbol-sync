using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

public class CardDetailPayload
{
	public RectTransform Rect;

	public Card Card;

	public CardDetailPayload(RectTransform rect, Card card)
	{
		Rect = rect;
		Card = card;
	}
}
