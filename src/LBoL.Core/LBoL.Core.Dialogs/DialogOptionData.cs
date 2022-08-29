using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Dialogs;

public class DialogOptionData
{
	private struct CardEntry
	{
		public Card Card { get; set; }

		public bool IsRandomResult { get; set; }
	}

	private struct ExhibitEntry
	{
		public Exhibit Exhibit { get; set; }

		public bool IsRandomResult { get; set; }
	}

	private readonly List<CardEntry> _cards = new List<CardEntry>();

	private readonly List<ExhibitEntry> _exhibits = new List<ExhibitEntry>();

	public bool IsActive { get; set; } = true;

	public string Title { get; private set; }

	public string Content { get; private set; }

	public bool IsEmpty
	{
		get
		{
			if (_cards.Empty())
			{
				return _exhibits.Empty();
			}
			return false;
		}
	}

	public bool ContainsRandomResult
	{
		get
		{
			if (!_cards.Any((CardEntry c) => c.IsRandomResult))
			{
				return _exhibits.Any((ExhibitEntry c) => c.IsRandomResult);
			}
			return true;
		}
	}

	public void AddCard(Card card, bool isRandomResult)
	{
		_cards.Add(new CardEntry
		{
			Card = card,
			IsRandomResult = isRandomResult
		});
	}

	public void AddExhibit(Exhibit exhibit, bool isRandomResult)
	{
		_exhibits.Add(new ExhibitEntry
		{
			Exhibit = exhibit,
			IsRandomResult = isRandomResult
		});
	}

	public void AddTooltip(string title, string content)
	{
		Title = title;
		Content = content;
	}

	public IEnumerable<Card> GetCards(bool containsRandomResult)
	{
		if (!containsRandomResult)
		{
			return from c in _cards
				where !c.IsRandomResult
				select c.Card;
		}
		return _cards.Select((CardEntry c) => c.Card);
	}

	public IEnumerable<Exhibit> GetExhibits(bool containsRandomResult)
	{
		if (!containsRandomResult)
		{
			return from e in _exhibits
				where !e.IsRandomResult
				select e.Exhibit;
		}
		return _exhibits.Select((ExhibitEntry e) => e.Exhibit);
	}
}
