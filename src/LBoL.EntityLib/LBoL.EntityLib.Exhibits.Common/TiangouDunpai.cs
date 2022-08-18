using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class TiangouDunpai : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Player.DamageTaking, OnPlayerDamageTaking);
	}

	private void OnPlayerDamageTaking(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack)
		{
			int num = (int)damageInfo.Damage;
			if (num <= Value1 && num > Value2)
			{
				NotifyActivating();
				args.DamageInfo = damageInfo.ReduceActualDamageBy(num - Value2);
				args.AddModifier(this);
			}
		}
	}
}
