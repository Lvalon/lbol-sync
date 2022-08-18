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
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.ManaConsumed, OnManaConsumed);
	}

	private IEnumerable<BattleAction> OnManaConsumed(ManaEventArgs args)
	{
		Counter += args.Value.White;
		Counter += args.Value.Philosophy;
		(int result, int remainder) tuple = Counter.DivRem(Value1);
		int item = tuple.result;
		int item2 = tuple.remainder;
		Counter = item2;
		if (item != 0)
		{
			NotifyActivating();
			yield return new HealAction(Owner, Owner, item * Value2);
		}
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
	}
}
