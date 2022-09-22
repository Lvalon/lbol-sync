using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class MomentPowerSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatusEffectAdding, OnSeAdding);
	}

	private IEnumerable<BattleAction> OnSeAdding(StatusEffectApplyEventArgs args)
	{
		StatusEffect se = args.Effect;
		if (se is TempFirepower)
		{
			NotifyActivating();
			int level = Level;
			if (level >= se.Level)
			{
				args.CancelBy(this);
				yield return new ApplyStatusEffectAction<Firepower>(Owner, se.Level);
			}
			else
			{
				se.Level -= level;
				yield return new ApplyStatusEffectAction<Firepower>(Owner, level);
			}
		}
		if (se is TempSpirit)
		{
			NotifyActivating();
			int level2 = Level;
			if (level2 >= se.Level)
			{
				args.CancelBy(this);
				yield return new ApplyStatusEffectAction<Spirit>(Owner, se.Level);
			}
			else
			{
				se.Level -= level2;
				yield return new ApplyStatusEffectAction<Spirit>(Owner, level2);
			}
		}
	}
}
