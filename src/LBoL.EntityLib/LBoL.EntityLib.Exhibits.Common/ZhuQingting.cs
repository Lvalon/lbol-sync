using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ZhuQingting : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		Counter++;
		(int result, int remainder) tuple = Counter.DivRem(Value1);
		int item = tuple.result;
		int item2 = tuple.remainder;
		Counter = item2;
		if (item != 0)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Graze>(Owner, Value2);
		}
	}
}
