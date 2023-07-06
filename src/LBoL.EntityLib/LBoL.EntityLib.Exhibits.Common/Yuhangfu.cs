using LBoL.Base.Extensions;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Common;

public sealed class Yuhangfu : Exhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Player.DamageTaking, OnPlayerDamageTaking);
	}

	private void OnPlayerDamageTaking(DamageEventArgs args)
	{
		if (args.DamageInfo.Damage.RoundToInt() > 0)
		{
			NotifyActivating();
			args.DamageInfo = args.DamageInfo.ReduceActualDamageBy(Value1);
			args.AddModifier(this);
		}
	}
}
