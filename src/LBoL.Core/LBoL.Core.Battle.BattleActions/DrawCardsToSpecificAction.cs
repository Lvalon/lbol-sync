using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class DrawCardsToSpecificAction : SimpleAction
{
	private readonly int _count;

	private readonly List<Card> _cards = new List<Card>();

	public IReadOnlyList<Card> DrawnCards => _cards.AsReadOnly();

	public override bool IsCanceled => false;

	public DrawCardsToSpecificAction(int count = 1)
	{
		_count = count;
	}

	protected override void ResolvePhase()
	{
		React(new Reactor(ResolvePhaseEnumerator()));
	}

	private IEnumerable<BattleAction> ResolvePhaseEnumerator()
	{
		int num = _count - Battle.HandZone.Count;
		if (num > 0)
		{
			yield return new DrawManyCardAction(num);
		}
	}
}
