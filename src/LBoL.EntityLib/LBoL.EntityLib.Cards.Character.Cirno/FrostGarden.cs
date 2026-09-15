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
public sealed class FrostGarden : Card
{
	public override bool Triggered => IsForceCost;

	public override bool IsForceCost
	{
		get
		{
			if (Battle != null)
			{
				return Battle.HandZone.Any((Card card) => card.CardType == CardType.Friend && card.Summoned);
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		foreach (BattleAction item in DebuffAction<Cold>(Battle.AllAliveEnemies, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f))
		{
			yield return item;
		}
		if (!Battle.BattleShouldEnd && IsUpgraded)
		{
			yield return BuffAction<NextTurnColdAll>(1);
		}
	}
}
