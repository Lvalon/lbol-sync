using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class KisumeAttack : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.TurnCardUsageHistory.Count == 0;
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction(cast: false);
		yield return AttackAction(selector);
		if (PlayInTriggered)
		{
			EnemyUnit selectedEnemy = selector.SelectedEnemy;
			if (selectedEnemy.IsAlive && Value1 > 0)
			{
				yield return DebuffAction<LockedOn>(selectedEnemy, Value1);
			}
		}
	}
}
