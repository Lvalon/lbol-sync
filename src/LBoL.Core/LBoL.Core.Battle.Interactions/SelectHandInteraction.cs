using System;
using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.Interactions;

public class SelectHandInteraction : Interaction
{
	private IReadOnlyList<Card> _selectedCards;

	public int Min { get; }

	public int Max { get; }

	public bool Sortable { get; set; }

	public IReadOnlyList<Card> PendingCards { get; }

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
				throw new InvalidOperationException(string.Format("Invalid {0} count = {1} for {2}", "value", value.Count, "SelectHandInteraction"));
			}
			_selectedCards = value;
		}
	}

	public SelectHandInteraction(int min, int max, IEnumerable<Card> cards)
	{
		Min = min;
		Max = max;
		Sortable = Max > 1;
		PendingCards = new List<Card>(cards).AsReadOnly();
	}
}
