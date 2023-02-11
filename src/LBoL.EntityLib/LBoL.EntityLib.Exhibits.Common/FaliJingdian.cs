using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class FaliJingdian : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.UsUsed, OnUsUsed);
	}

	private IEnumerable<BattleAction> OnUsUsed(UsUsingEventArgs args)
	{
		NotifyActivating();
		yield return new GainManaAction(Mana);
	}
}
