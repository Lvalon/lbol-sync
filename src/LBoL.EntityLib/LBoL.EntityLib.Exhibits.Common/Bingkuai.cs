using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Bingkuai : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.ManaConsumed, OnManaConsumed);
	}

	private IEnumerable<BattleAction> OnManaConsumed(ManaEventArgs args)
	{
		Counter += args.Value.Blue;
		Counter += args.Value.Philosophy;
		(int result, int remainder) tuple = Counter.DivRem(Value1);
		int item = tuple.result;
		int item2 = tuple.remainder;
		Counter = item2;
		if (item != 0)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, Owner, 0, Value2 * item, BlockShieldType.Normal, cast: false);
		}
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
	}
}
