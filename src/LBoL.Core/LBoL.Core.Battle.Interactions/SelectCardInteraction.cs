using System;
using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.Interactions;

public class SelectCardInteraction : Interaction
{
	private IReadOnlyList<Card> _selectedCards;

	public int Min { get; }

	public int Max { get; }

	public bool Sortable { get; set; }

	public IReadOnlyList<Card> PendingCards { get; }

	public SelectedCardHandling Handling { get; }

	public IReadOnlyList<Card> SelectedCards
	{
		get
		{
			return _selectedCards;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.Count < Min || value.Count > Max)
			{
				throw new InvalidOperationException(string.Format("Invalid {0} count = {1} for {2}", "value", value.Count, "SelectCardInteraction"));
			}
			_selectedCards = value;
		}
	}

	public SelectCardInteraction(int min, int max, IEnumerable<Card> cards, SelectedCardHandling handling = SelectedCardHandling.DoNothing)
	{
		Min = min;
		Max = max;
		Sortable = Max > 1;
		PendingCards = new List<Card>(cards).AsReadOnly();
		Handling = handling;
	}

	public SelectCardInteraction(int min, int max, bool sortable, IEnumerable<Card> cards, SelectedCardHandling handling = SelectedCardHandling.DoNothing)
	{
		Min = min;
		Max = max;
		Sortable = sortable;
		PendingCards = new List<Card>(cards).AsReadOnly();
		Handling = handling;
	}
}
