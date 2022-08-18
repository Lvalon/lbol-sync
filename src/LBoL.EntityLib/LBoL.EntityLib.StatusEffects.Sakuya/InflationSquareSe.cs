using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class InflationSquareSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.StatusEffectRemoved, OnStatusEffectRemoved);
	}

	private IEnumerable<BattleAction> OnStatusEffectRemoved(StatusEffectEventArgs args)
	{
		if (args.Effect is Amulet)
		{
			yield return new ApplyStatusEffectAction<Weak>(Battle.Player, Level);
			yield return new ApplyStatusEffectAction<Vulnerable>(Battle.Player, Level);
			yield return new ApplyStatusEffectAction<Fragil>(Battle.Player, Level);
		}
	}
}
