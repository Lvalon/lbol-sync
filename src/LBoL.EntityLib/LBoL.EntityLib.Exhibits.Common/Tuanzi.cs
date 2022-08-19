using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Tuanzi : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleEnding, OnBattleEnding);
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs args)
	{
		if (Owner.IsAlive)
		{
			NotifyActivating();
			yield return new HealAction(Owner, Owner, Value1);
			yield return new GainPowerAction(Value2);
		}
	}
}
