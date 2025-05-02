using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;
using LBoL.EntityLib.Mixins;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class LouguanJian : Exhibit, ILouguanJian, INotifyActivating
{
	public Unit LouguanJianOwner => Owner;

	int ILouguanJian.Multiplier => Value1;

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.StatisticalTotalDamageDealt, ((ILouguanJian)this).OnStatisticalDamageDealt);
	}
}
