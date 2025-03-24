using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class JingesiYushou : Exhibit
{
	protected override void OnEnterBattle()
	{
		Active = true;
		ReactBattleEvent(GameRun.Player.StatusEffectAdding, OnStatusEffectAdding);
	}

	private IEnumerable<BattleAction> OnStatusEffectAdding(StatusEffectApplyEventArgs args)
	{
		if (Active && args.Effect.Type == StatusEffectType.Negative)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, 0, Value1, BlockShieldType.Normal, cast: false);
			Active = false;
			Blackout = true;
		}
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}
}
