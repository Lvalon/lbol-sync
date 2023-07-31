using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class BladePower : Card
{
	public override bool Triggered => DeltaValue1 > 0;

	private IEnumerable<BattleAction> EnterHandReactor()
	{
		if (!Battle.BattleShouldEnd)
		{
			if (Zone != CardZone.Hand)
			{
				Debug.LogWarning(Name + " is not in hand.");
			}
			else
			{
				DeltaValue1 = ConfigValue1;
			}
		}
		yield break;
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand && Battle.HandZone.Count == 1)
		{
			React(EnterHandReactor());
		}
	}

	public override IEnumerable<BattleAction> OnDraw()
	{
		if (Battle.HandZone.Count != 1)
		{
			return null;
		}
		return EnterHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (!Battle.BattleShouldEnd && srcZone == CardZone.Hand && dstZone != CardZone.Hand)
		{
			DeltaValue1 = 0;
		}
		if (dstZone != CardZone.Hand || Battle.HandZone.Count != 1)
		{
			return null;
		}
		return EnterHandReactor();
	}

	public override IEnumerable<BattleAction> OnDiscard(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd && srcZone == CardZone.Hand)
		{
			DeltaValue1 = 0;
		}
		return base.OnDiscard(srcZone);
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd && srcZone == CardZone.Hand)
		{
			DeltaValue1 = 0;
		}
		return base.OnExile(srcZone);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Firepower>(Value1);
	}
}
