using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Zhuzi : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.DamageReceived, OnPlayerDamageReceived);
	}

	private IEnumerable<BattleAction> OnPlayerDamageReceived(DamageEventArgs args)
	{
		if (args.DamageInfo.IsGrazed)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}
}
