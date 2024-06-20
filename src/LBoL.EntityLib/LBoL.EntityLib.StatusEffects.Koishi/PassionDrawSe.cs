using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class PassionDrawSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.StatusEffectAdded, OnPlayerSeAdded);
	}

	private IEnumerable<BattleAction> OnPlayerSeAdded(StatusEffectApplyEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Effect is MoodPassion)
		{
			NotifyActivating();
			yield return new DrawManyCardAction(Level);
		}
	}
}
