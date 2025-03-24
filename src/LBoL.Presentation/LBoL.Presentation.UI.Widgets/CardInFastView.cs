using LBoL.Core;
using LBoL.Core.Cards;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class CardInFastView : MonoBehaviour
{
	[SerializeField]
	private CardWidget cardWidget;

	[SerializeField]
	private TextMeshProUGUI cardCount;

	public void SetCard(Card card, int count, bool isOthers)
	{
		cardWidget.Card = card;
		if (isOthers)
		{
			cardCount.text = "Game.OtherCards".Localize() + $"x{count}";
		}
		else
		{
			cardCount.text = ((count > 1) ? $"x{count}" : null);
		}
	}
}
