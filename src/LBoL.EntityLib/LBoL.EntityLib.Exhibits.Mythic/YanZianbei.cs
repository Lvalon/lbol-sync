using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class YanZianbei : MythicExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnTurnStarted);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs arg)
	{
		NotifyActivating();
		yield return new HealAction(Owner, Owner, Value1);
	}
}
