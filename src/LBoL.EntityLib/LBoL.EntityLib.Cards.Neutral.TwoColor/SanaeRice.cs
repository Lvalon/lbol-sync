using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SanaeRice : Card
{
	protected override int AdditionalDamage => Battle.ExileZone.Count;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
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
			yield return new HealAction(Battle.Player, Battle.Player, num);
		}
	}
}
