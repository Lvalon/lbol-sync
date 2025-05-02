using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Mixins;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class LouguanJianSe : StatusEffect, ILouguanJian, INotifyActivating
{
	public Unit LouguanJianOwner => Owner;

	int ILouguanJian.Multiplier => Level;

	public int TriggerCount { get; private set; }

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatisticalTotalDamageDealt, ((ILouguanJian)this).OnStatisticalDamageDealt);
	}

	void ILouguanJian.OnTriggered()
	{
		int triggerCount = TriggerCount + 1;
		TriggerCount = triggerCount;
	}
}
