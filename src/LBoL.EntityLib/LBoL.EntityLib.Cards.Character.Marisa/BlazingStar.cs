using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.ExtraTurn;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class BlazingStar : LimitedStopTimeCard
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return BuffAction<ExtraTurn>(1);
		yield return BuffAction<TurnStartDontLoseBlock>(1);
		if (Limited)
		{
			yield return DebuffAction<TimeIsLimited>(Battle.Player, 1);
		}
		yield return new RequestEndPlayerTurnAction();
	}
}
