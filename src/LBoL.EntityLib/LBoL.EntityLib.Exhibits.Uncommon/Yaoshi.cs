using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class Yaoshi : Exhibit
{
	private bool _active;

	protected override void OnEnterBattle()
	{
		_active = true;
		ReactBattleEvent(Battle.Player.DamageReceived, OnPlayerDamageReceived);
	}

	private IEnumerable<BattleAction> OnPlayerDamageReceived(DamageEventArgs args)
	{
		if (_active && args.DamageInfo.Damage > 0f)
		{
			NotifyActivating();
			_active = false;
			yield return new GainManaAction(Mana);
		}
	}
}
