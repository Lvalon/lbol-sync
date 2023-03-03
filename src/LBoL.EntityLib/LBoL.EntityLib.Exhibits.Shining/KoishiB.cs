using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class KoishiB : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.StatusEffectAdded, OnSeAdded);
	}

	private IEnumerable<BattleAction> OnSeAdded(StatusEffectApplyEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Effect is Benwo)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, 0, Value1);
		}
	}
}
