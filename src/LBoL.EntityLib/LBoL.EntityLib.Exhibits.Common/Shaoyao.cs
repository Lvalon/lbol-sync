using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Shaoyao : Exhibit
{
	private int _remainTimes;

	protected override void OnEnterBattle()
	{
		_remainTimes = Value3;
		ReactBattleEvent(Battle.ManaConsumed, OnManaConsumed);
	}

	private IEnumerable<BattleAction> OnManaConsumed(ManaEventArgs args)
	{
		if (_remainTimes <= 0)
		{
			yield break;
		}
		Counter += args.Value.White;
		Counter += args.Value.Philosophy;
		(int, int) tuple = Counter.DivRem(Value1);
		int div = tuple.Item1;
		int item = tuple.Item2;
		Counter = item;
		if (div != 0)
		{
			div = Math.Min(div, _remainTimes);
			NotifyActivating();
			yield return new HealAction(Owner, Owner, Value2 * div);
			_remainTimes -= div;
			if (_remainTimes <= 0)
			{
				Counter = 0;
				Blackout = true;
			}
		}
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
		Blackout = false;
	}
}
