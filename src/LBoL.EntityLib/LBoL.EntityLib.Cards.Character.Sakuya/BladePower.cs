using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class BladePower : Card
{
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
		if (dstZone != CardZone.Hand || Battle.HandZone.Count != 1)
		{
			return null;
		}
		return EnterHandReactor();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand && Battle.HandZone.Count == 1)
		{
			React(EnterHandReactor());
		}
	}

	private IEnumerable<BattleAction> EnterHandReactor()
	{
		if (!Battle.BattleShouldEnd)
		{
			if (Zone != CardZone.Hand)
			{
				Debug.LogWarning(Name + " is not in hand.");
				yield break;
			}
			yield return BuffAction<Firepower>(Value1);
			yield return new ExileCardAction(this);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value2);
	}
}
