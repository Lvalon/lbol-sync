using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class GatherFairy : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		for (int i = 0; i < Value1; i++)
		{
			Card card = Battle.DrawZone.FirstOrDefault((Card c) => c.Cost.Amount > 2);
			if (card != null)
			{
				yield return new DrawSelectedCardAction(card);
				card.SetTurnCost(card.TurnCost - ManaGroup.Anys(1));
				card.IsRetain = true;
			}
		}
	}
}
