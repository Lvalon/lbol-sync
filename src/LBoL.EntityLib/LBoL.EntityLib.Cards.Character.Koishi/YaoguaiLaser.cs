using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class YaoguaiLaser : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction(cast: false);
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			yield return new FollowAttackAction(selector);
			if (!Battle.BattleShouldEnd && TriggeredAnyhow)
			{
				yield return new FollowAttackAction(selector);
			}
		}
	}
}
