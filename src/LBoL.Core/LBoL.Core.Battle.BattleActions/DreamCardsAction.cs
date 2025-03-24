using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DreamCardsAction : SimpleAction
{
	private readonly int _count;

	private int _playFollowCount;

	private readonly List<Card> _cards = new List<Card>();

	public IReadOnlyList<Card> Cards => _cards.AsReadOnly();

	public override bool IsCanceled => false;

	public DreamCardsAction(int count, int playFollowCount = 0)
	{
		_count = count;
		_playFollowCount = playFollowCount;
	}

	protected override void ResolvePhase()
	{
		React(new Reactor(ResolvePhaseEnumerator()));
	}

	private IEnumerable<BattleAction> ResolvePhaseEnumerator()
	{
		if (!Battle.DrawZone.NotEmpty())
		{
			yield break;
		}
		_cards.AddRange(Battle.DrawZone.Take(_count));
		foreach (Card card in _cards)
		{
			if (_playFollowCount > 0 && card.IsFollowCard)
			{
				yield return new PlayCardAction(card);
				_playFollowCount--;
			}
			else
			{
				yield return new MoveCardAction(card, CardZone.Discard)
				{
					DreamCardsAction = this
				};
				card.IsDreamCard = true;
			}
		}
	}
}
