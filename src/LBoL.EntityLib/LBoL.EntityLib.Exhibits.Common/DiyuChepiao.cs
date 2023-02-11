using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class DiyuChepiao : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.DamageReceived, OnPlayerDamageReceived);
	}

	private IEnumerable<BattleAction> OnPlayerDamageReceived(DamageEventArgs args)
	{
		if (args.DamageInfo.Damage > 0f)
		{
			NotifyActivating();
			if (Value1 > 1)
			{
				yield return new DrawManyCardAction(Value1);
			}
			else
			{
				yield return new DrawCardAction();
			}
		}
	}
}
