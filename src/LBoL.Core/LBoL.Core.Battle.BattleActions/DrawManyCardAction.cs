using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class DrawManyCardAction : SimpleAction
{
	private readonly int _count;

	private readonly List<Card> _cards = new List<Card>();

	public IReadOnlyList<Card> DrawnCards => _cards.AsReadOnly();

	public override bool IsCanceled => false;

	public DrawManyCardAction(int count)
	{
		_count = count;
	}

	protected override void ResolvePhase()
	{
		React(new Reactor(ResolvePhaseEnumerator()));
	}

	private IEnumerable<BattleAction> ResolvePhaseEnumerator()
	{
		int i = 0;
		while (i < _count)
		{
			DrawCardAction draw = new DrawCardAction();
			yield return draw;
			if (draw.Args.Card != null)
			{
				_cards.Add(draw.Args.Card);
			}
			int num = i + 1;
			i = num;
		}
	}
}
