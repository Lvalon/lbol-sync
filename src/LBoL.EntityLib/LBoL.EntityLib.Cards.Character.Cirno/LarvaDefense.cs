using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Character.Cirno.Friend;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class LarvaDefense : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.HandZone.Any((Card card) => card is LarvaFriend && card.Summoned);
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		foreach (BattleAction item in DebuffAction<Weak>(Battle.AllAliveEnemies, 0, Value1, 0, 0, startAutoDecreasing: true, 0.1f))
		{
			yield return item;
		}
		foreach (BattleAction item2 in DebuffAction<Vulnerable>(Battle.AllAliveEnemies, 0, Value1, 0, 0, startAutoDecreasing: true, 0.1f))
		{
			yield return item2;
		}
		if (!PlayInTriggered)
		{
			yield break;
		}
		foreach (BattleAction item3 in DebuffAction<Poison>(Battle.AllAliveEnemies, Value2, 0, 0, 0, startAutoDecreasing: true, 0.1f))
		{
			yield return item3;
		}
	}
}
