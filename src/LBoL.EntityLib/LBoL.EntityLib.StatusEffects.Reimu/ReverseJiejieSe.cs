using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class ReverseJiejieSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.StatusEffectRemoved, StatusEffectRemoved);
	}

	private IEnumerable<BattleAction> StatusEffectRemoved(StatusEffectEventArgs args)
	{
		if (args.Effect.Type == StatusEffectType.Positive)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, 0, Level, BlockShieldType.Direct, cast: false);
		}
	}
}
