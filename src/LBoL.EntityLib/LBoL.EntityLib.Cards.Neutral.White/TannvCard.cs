using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class TannvCard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.DrawZone.Count > 0)
		{
			Card drawCard = Battle.DrawZone.First();
			yield return new MoveCardAction(drawCard, CardZone.Hand);
			drawCard.SetTurnCost(Mana);
		}
		if (Battle.DiscardZone.Count > 0)
		{
			Card drawCard = Battle.DiscardZone.Last();
			yield return new MoveCardAction(drawCard, CardZone.Hand);
			drawCard.SetTurnCost(Mana);
		}
	}
}
