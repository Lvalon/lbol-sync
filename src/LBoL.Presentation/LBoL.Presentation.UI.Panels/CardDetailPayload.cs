using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

public class CardDetailPayload
{
	public RectTransform Rect;

	public Card Card;

	public bool PreventRightClickHide;

	public CardDetailPayload(RectTransform rect, Card card, bool preventRightClickHide = false)
	{
		Rect = rect;
		Card = card;
		PreventRightClickHide = preventRightClickHide;
	}
}
