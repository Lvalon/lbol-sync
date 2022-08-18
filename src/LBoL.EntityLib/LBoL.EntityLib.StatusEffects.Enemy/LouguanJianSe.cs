using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Mixins;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class LouguanJianSe : StatusEffect, ILouguanJian, INotifyActivating
{
	int ILouguanJian.Multiplier => Level;

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatisticalTotalDamageDealt, ((ILouguanJian)this).OnStatisticalDamageDealt);
	}
}
