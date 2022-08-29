using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class ExileManyCardAction : SimpleAction
{
	private readonly Card[] _cards;

	public Card[] Cards => _cards;

	public ExileManyCardAction(IEnumerable<Card> cards)
	{
		_cards = cards.ToArray();
	}

	protected override void ResolvePhase()
	{
		React(new Reactor(_cards.Select((Card c) => new ExileCardAction(c, this))));
	}
}
