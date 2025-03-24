using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Yaoshi : Exhibit
{
	protected override void OnEnterBattle()
	{
		Active = true;
		ReactBattleEvent(Battle.Player.DamageReceived, OnPlayerDamageReceived);
	}

	private IEnumerable<BattleAction> OnPlayerDamageReceived(DamageEventArgs args)
	{
		if (Active && args.DamageInfo.Damage > 0f)
		{
			NotifyActivating();
			Active = false;
			yield return new GainManaAction(Mana);
			Blackout = true;
		}
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}
}
