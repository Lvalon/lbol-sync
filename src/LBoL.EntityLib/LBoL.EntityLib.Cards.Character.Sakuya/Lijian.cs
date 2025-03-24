using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class Lijian : Card
{
	public override bool OnDrawVisual => false;

	public override bool OnMoveVisual => false;

	public override IEnumerable<BattleAction> OnDraw()
	{
		return EnterHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (dstZone != CardZone.Hand)
		{
			return null;
		}
		return EnterHandReactor();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand)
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
			}
			else
			{
				DecreaseBaseCost(Mana);
			}
		}
		yield break;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit enemy = selector.GetEnemy(Battle);
		yield return new DamageAction(Battle.Player, enemy, Damage, GunName);
		yield return new DrawManyCardAction(Value1);
	}
}
