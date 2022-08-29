using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class PrivateVision : Card
{
	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.StatisticalTotalDamageDealt, OnPlayerDamageDealt);
	}

	private IEnumerable<BattleAction> OnPlayerDamageDealt(StatisticalDamageEventArgs args)
	{
		if (Battle.BattleShouldEnd || args.Cause != ActionCause.Card || args.ActionSource != this)
		{
			yield break;
		}
		int num = 0;
		foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item in args.ArgsTable)
		{
			item.Deconstruct(out var _, out var value);
			foreach (DamageEventArgs item2 in value)
			{
				num += (int)item2.DamageInfo.Damage;
			}
		}
		if (num > 0)
		{
			yield return BuffAction<Reflect>(num);
			if (Battle.Player.HasStatusEffect<Reflect>())
			{
				Battle.Player.GetStatusEffect<Reflect>().Gun = GunName;
			}
		}
	}
}
