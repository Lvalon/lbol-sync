using System;
using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.Interactions;

public class MiniSelectCardInteraction : Interaction
{
	private Card _selectedCard;

	public IReadOnlyList<Card> PendingCards { get; }

	public bool HasSlideInAnimation { get; }

	public Card SelectedCard
	{
		get
		{
			return _selectedCard;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			_selectedCard = value;
		}
	}

	public MiniSelectCardInteraction(IEnumerable<Card> cards, bool hasSlideInAnimation = false)
	{
		PendingCards = new List<Card>(cards).AsReadOnly();
		HasSlideInAnimation = hasSlideInAnimation;
	}
}
