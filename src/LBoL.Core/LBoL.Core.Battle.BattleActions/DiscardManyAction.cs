using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class DiscardManyAction : SimpleAction
{
	private readonly Card[] _cards;

	public override bool IsCanceled => false;

	public DiscardManyAction(IEnumerable<Card> cards)
	{
		_cards = cards.ToArray();
	}

	protected override void ResolvePhase()
	{
		React(new Reactor(_cards.Select((Card c) => new DiscardAction(c))));
	}
}
