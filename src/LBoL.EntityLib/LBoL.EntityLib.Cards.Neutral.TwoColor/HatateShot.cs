using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class HatateShot : Card
{
	[UsedImplicitly]
	public int Special
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			if (Playing)
			{
				return Value1 * Battle.BattleMana.Amount;
			}
			return Value1 * Math.Max(Battle.BattleMana.Amount - Cost.Amount, 0);
		}
	}

	protected override int AdditionalBlock => Special;

	private bool Playing { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.ManaGained, Check);
		HandleBattleEvent(Battle.ManaLost, Check);
	}

	private void Check(ManaEventArgs args)
	{
		if (Zone == CardZone.Hand)
		{
			NotifyChanged();
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Playing = true;
		yield return DefenseAction();
		Playing = false;
	}
}
