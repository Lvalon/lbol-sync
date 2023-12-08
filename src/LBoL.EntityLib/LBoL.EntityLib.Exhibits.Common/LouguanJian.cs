using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Mixins;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class LouguanJian : ShiningExhibit, ILouguanJian, INotifyActivating
{
	int ILouguanJian.Multiplier => Value1;

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.StatisticalTotalDamageDealt, ((ILouguanJian)this).OnStatisticalDamageDealt);
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}
}
