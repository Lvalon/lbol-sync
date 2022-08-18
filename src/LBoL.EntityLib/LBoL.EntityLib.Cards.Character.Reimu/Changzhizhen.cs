using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class Changzhizhen : Card
{
	public override bool OnRetainVisual => false;

	public override IEnumerable<BattleAction> OnRetain()
	{
		if (!Battle.BattleShouldEnd)
		{
			EnemyUnit enemyUnit = Battle.EnemyGroup.Alives.SampleOrDefault(Battle.GameRun.BattleRng);
			if (enemyUnit != null)
			{
				NotifyActivating();
				yield return new DamageAction(Battle.Player, enemyUnit, DamageInfo.Reaction(Value1));
			}
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		DeltaValue1 += Value2;
		yield break;
	}
}
