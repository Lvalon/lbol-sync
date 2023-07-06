using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class SummerParty : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<FrostArmor>(Value1);
		foreach (Card item in Battle.HandZone.Where((Card card) => card.CardType == CardType.Friend))
		{
			item.NotifyActivating();
			item.Loyalty += Value2;
		}
	}
}
