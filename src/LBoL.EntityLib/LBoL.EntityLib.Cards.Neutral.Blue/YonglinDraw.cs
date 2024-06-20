using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class YonglinDraw : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		DrawManyCardAction drawAction = new DrawManyCardAction(Value1);
		yield return drawAction;
		foreach (Card drawnCard in drawAction.DrawnCards)
		{
			drawnCard.DecreaseTurnCost(Mana);
		}
	}
}
