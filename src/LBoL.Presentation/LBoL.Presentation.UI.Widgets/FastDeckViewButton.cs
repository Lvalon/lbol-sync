using System;
using LBoL.Presentation.UI.Panels;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Widgets;

public class FastDeckViewButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private enum Deck
	{
		Draw,
		Discard
	}

	[SerializeField]
	private Deck deck;

	[SerializeField]
	private CardUi cardUi;

	public void OnPointerEnter(PointerEventData eventData)
	{
		switch (deck)
		{
		case Deck.Draw:
			cardUi.ShowDrawFastView();
			break;
		case Deck.Discard:
			cardUi.ShowDiscardFastView();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		switch (deck)
		{
		case Deck.Draw:
			cardUi.HideDrawFastView();
			break;
		case Deck.Discard:
			cardUi.HideDiscardFastView();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
