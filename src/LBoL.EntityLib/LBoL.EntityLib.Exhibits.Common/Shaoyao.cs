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
	private int HealAmount { get; set; }

	protected override void OnEnterBattle()
	{
		HealAmount = Value2;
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
		if (item == 0 || HealAmount <= 0)
		{
			yield break;
		}
		NotifyActivating();
		int num = 0;
		for (int i = 0; i < item; i++)
		{
			num += HealAmount;
			int healAmount = HealAmount - 1;
			HealAmount = healAmount;
			if (HealAmount == 0)
			{
				break;
			}
		}
		yield return new HealAction(Owner, Owner, num);
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
	}
}
