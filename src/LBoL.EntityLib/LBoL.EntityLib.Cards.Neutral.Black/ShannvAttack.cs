using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class ShannvAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (IsUpgraded)
		{
			foreach (BattleAction item in DebuffAction<Poison>(Battle.AllAliveEnemies, Value1, 0, 0, 0, startAutoDecreasing: true, 0.1f))
			{
				yield return item;
			}
		}
		else
		{
			yield return DebuffAction<Poison>(selector.SelectedEnemy, Value1);
		}
	}
}
