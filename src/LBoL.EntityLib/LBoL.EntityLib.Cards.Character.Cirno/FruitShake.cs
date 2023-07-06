using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FruitShake : Card
{
	public override bool Triggered => Battle?.PlayerSummonAFriendThisTurn ?? false;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd && PlayInTriggered)
		{
			yield return AttackAction(Battle.AllAliveEnemies);
		}
	}
}
