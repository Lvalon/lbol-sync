using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class WaijieYouxiji : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleEnding, OnBattleEnding);
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs args)
	{
		NotifyActivating();
		yield return new GainPowerAction(Value1);
	}
}
