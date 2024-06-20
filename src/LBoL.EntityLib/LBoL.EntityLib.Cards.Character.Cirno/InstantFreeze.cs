using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Cirno;
using LBoL.EntityLib.StatusEffects.ExtraTurn;

namespace LBoL.EntityLib.Cards.Character.Cirno;

public sealed class InstantFreeze : LimitedStopTimeCard
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		foreach (BattleAction item in DebuffAction<Cold>(Battle.AllAliveEnemies, 0, 0, 0, 0, startAutoDecreasing: true, 0.03f))
		{
			yield return item;
		}
		if (!Battle.BattleShouldEnd)
		{
			yield return BuffAction<ExtraTurn>(1);
			if (Limited)
			{
				yield return DebuffAction<TimeIsLimited>(Battle.Player, 1);
			}
			yield return new RequestEndPlayerTurnAction();
		}
	}
}
