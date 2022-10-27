using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class ModuoluoFireSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.ManaConsumed, OnManaConsumed);
	}

	private IEnumerable<BattleAction> OnManaConsumed(ManaEventArgs args)
	{
		ManaGroup value = args.Value;
		if (value.Philosophy > 0)
		{
			NotifyActivating();
			int num = Level * value.Philosophy;
			string gunName = "秽火";
			if (num > 10)
			{
				gunName = "秽火B";
			}
			if (num > 20)
			{
				gunName = "秽火C";
			}
			yield return new DamageAction(Battle.Player, Battle.EnemyGroup.Alives, DamageInfo.Reaction(num), gunName);
		}
	}
}
