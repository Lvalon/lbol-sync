using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class RemiliaMidnight : DisposableCard
{
	protected override void OnEnterBattle(BattleController battle)
	{
		int level = battle.GameRun.CurrentStage.Level;
		if (level > 1)
		{
			DecreaseBaseCost(Mana * (level - 1));
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector, "ReimiNight0");
		if (!Battle.BattleShouldEnd)
		{
			yield return AttackAction(selector, "ReimiNight1");
			if (!Battle.BattleShouldEnd)
			{
				yield return AttackAction(Battle.AllAliveEnemies, "ReimiNight2", Damage);
			}
		}
	}
}
