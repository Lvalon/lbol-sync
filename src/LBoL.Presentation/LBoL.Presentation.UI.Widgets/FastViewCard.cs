using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Presentation.UI.Widgets;

public class FastViewCard
{
	public const int MaxCount = 6;

	public readonly Card Card;

	public readonly int Count;

	public bool IsOthers;

	public static List<FastViewCard> CardsToFastViewCards(IEnumerable<Card> cards)
	{
		var list = (from c in cards
			group c by (Id: c.Id, IsUpgraded: c.IsUpgraded, UpgradeCounter: c.UpgradeCounter) into g
			select new
			{
				Card = g.First(),
				Count = g.Count()
			} into x
			orderby x.Count descending
			select x).ToList();
		bool flag = list.Count > 6;
		if (list.Count > 6)
		{
			list = list.Take(6).ToList();
		}
		List<FastViewCard> list2 = list.Select(d => new FastViewCard(d.Card, d.Count)).ToList();
		if (flag)
		{
			list2.Last().IsOthers = true;
		}
		return list2;
	}

	private FastViewCard(Card card, int count)
	{
		Card = card;
		Count = count;
	}
}
