using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class HpToPower : JadeBox
{
	protected override void OnAdded()
	{
		HandleGameRunEvent(GameRun.Player.DamageReceived, OnGamerunDamageReceived);
	}

	private void OnGamerunDamageReceived(DamageEventArgs args)
	{
		if (args.DamageInfo.Damage > 0f)
		{
			GameRun.GainPower((int)(args.DamageInfo.Damage * (float)Value1));
		}
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.DamageReceived, OnBattleDamageReceived);
		ReactBattleEvent(Battle.UsUsed, OnUsUsed);
	}

	private IEnumerable<BattleAction> OnBattleDamageReceived(DamageEventArgs args)
	{
		if (args.DamageInfo.Damage > 0f)
		{
			yield return new GainPowerAction((int)(args.DamageInfo.Damage * (float)Value1));
		}
	}

	private IEnumerable<BattleAction> OnUsUsed(UsUsingEventArgs args)
	{
		GameRun.LoseMaxHp(Value2);
		yield return null;
	}
}
