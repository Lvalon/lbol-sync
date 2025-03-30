using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class WanglingTideng : Exhibit
{
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 0)
			{
				return Id + "Inactive";
			}
			return Id;
		}
	}

	public override bool ShowCounter => false;

	protected override void OnEnterBattle()
	{
		Active = true;
		HandleBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(Battle.Player.DamageTaking, OnPlayerDamageTaking);
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}

	private void OnBattleStarted(GameEventArgs args)
	{
		Counter = 0;
	}

	private void OnPlayerDamageTaking(DamageEventArgs args)
	{
		if (Counter == 0)
		{
			DamageInfo damageInfo = args.DamageInfo;
			int num = damageInfo.Damage.RoundToInt();
			if (num >= 1)
			{
				NotifyActivating();
				Counter = 1;
				args.DamageInfo = damageInfo.ReduceActualDamageBy(num);
				args.AddModifier(this);
				Active = false;
				Blackout = true;
			}
		}
	}
}
