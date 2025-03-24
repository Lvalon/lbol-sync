using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class GatherFairy : Card
{
	[UsedImplicitly]
	public int MaxHand => 12;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<MaxHandSe>();
		yield return new DrawManyCardAction(Value1);
		if (Value2 <= 0)
		{
			yield break;
		}
		foreach (Card item in Battle.HandZone.Where((Card card) => card.CardType == CardType.Friend))
		{
			item.NotifyActivating();
			item.Loyalty += Value2;
		}
	}
}
