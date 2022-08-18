using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class JingshenYishi : Card
{
	private Card oneTargetHand;

	public override Interaction Precondition()
	{
		if (!IsUpgraded)
		{
			return null;
		}
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count == 1)
		{
			oneTargetHand = list[0];
		}
		if (list.Count <= 1)
		{
			return null;
		}
		return new SelectHandInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (IsUpgraded)
		{
			if (precondition != null)
			{
				Card card = ((SelectHandInteraction)precondition).SelectedCards[0];
				if (card != null)
				{
					yield return new ExileCardAction(card);
				}
			}
			else if (oneTargetHand != null)
			{
				yield return new ExileCardAction(oneTargetHand);
				oneTargetHand = null;
			}
		}
		else
		{
			List<Card> list = Battle.HandZone.Where((Card card3) => card3 != this).ToList();
			if (list.Count > 0)
			{
				Card card2 = list.Sample(GameRun.BattleRng);
				yield return new ExileCardAction(card2);
			}
		}
	}
}
