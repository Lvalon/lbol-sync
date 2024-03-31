using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class Appliance : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(unit.StatusEffectAdding, OnStatusEffectAdding);
	}

	private IEnumerable<BattleAction> OnStatusEffectAdding(StatusEffectApplyEventArgs args)
	{
		StatusEffect effect = args.Effect;
		if (effect is Weak || effect is Vulnerable)
		{
			args.CancelBy(this);
			NotifyActivating();
			yield return PerformAction.Sfx("Amulet");
			yield return PerformAction.SePop(Owner, args.Effect.Name);
		}
	}
}
