using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class KoishiG : ShiningExhibit
{
	private bool _enterPeace;

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.StatusEffectAdded, OnStatusEffectAdded);
	}

	private IEnumerable<BattleAction> OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is MindPeace)
		{
			yield return new CastBlockShieldAction(Battle.Player, Battle.Player, Value1, 0, BlockShieldType.Direct, cast: false);
		}
	}
}
