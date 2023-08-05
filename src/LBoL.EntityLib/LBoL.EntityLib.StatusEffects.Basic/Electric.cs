using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class Electric : StatusEffect
{
	public override string UnitEffectName => "ElectricLoop";

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs args)
	{
		if (args.Source != Owner && args.Source.IsAlive)
		{
			DamageInfo damageInfo = args.DamageInfo;
			if (damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f)
			{
				NotifyActivating();
				yield return new DamageAction(Owner, args.Source, DamageInfo.Reaction(Level), "电击");
			}
		}
	}
}
