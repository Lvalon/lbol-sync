using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class HualiIce : Card
{
	[UsedImplicitly]
	public int Countdown
	{
		get
		{
			if (Battle != null)
			{
				return Math.Max(Value1 - Battle.TurnCardUsageHistory.Count, 0);
			}
			return 0;
		}
	}

	public override bool Triggered => IsForceCost;

	public override bool IsForceCost
	{
		get
		{
			if (Battle != null)
			{
				return Countdown == 0;
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector.GetUnits(Battle));
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		for (int i = 0; i < Value2; i++)
		{
			foreach (BattleAction item in DebuffAction<Cold>(Battle.AllAliveEnemies, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f))
			{
				yield return item;
			}
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.CardUsed, (CardUsingEventArgs _) =>
		{
			if (Zone == CardZone.Hand)
			{
				NotifyChanged();
			}
		});
	}
}
