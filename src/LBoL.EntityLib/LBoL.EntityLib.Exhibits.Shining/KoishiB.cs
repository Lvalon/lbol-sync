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
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 0)
			{
				return Id + "Inactive";
			}
			return Id;
		}
	}

	public override bool ShowCounter => false;

	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.Player.StatusEffectAdded, OnSeAdded);
	}

	private IEnumerable<BattleAction> OnSeAdded(StatusEffectApplyEventArgs args)
	{
		if (Counter == 0 && !Battle.BattleShouldEnd && args.Effect is MindPassion)
		{
			NotifyActivating();
			Counter = 1;
			yield return new ApplyStatusEffectAction<Love>(Battle.Player, Value1);
		}
	}

	private void OnBattleStarted(GameEventArgs args)
	{
		Counter = 0;
	}
}
