using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Xiangrikui : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		Counter = (Counter + 1) % Value1;
		if (Counter >= Value2 && Counter <= Value3)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
		int num = Counter + 1;
		Active = num >= Value2 && num <= Value3;
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
	}
}
