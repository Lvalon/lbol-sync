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
public sealed class FreezeRiver : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card card = Battle.DrawZone.LastOrDefault();
		if (card != null)
		{
			if (IsUpgraded)
			{
				card.SetBaseCost(Mana);
			}
			else
			{
				card.SetTurnCost(Mana);
			}
			yield return new MoveCardAction(card, CardZone.Hand);
		}
	}
}
