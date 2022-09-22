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

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectRemoved, StatusEffectRemoved);
	}

	private void StatusEffectRemoved(StatusEffectEventArgs args)
	{
		if (Zone == CardZone.Hand && args.Effect.Type == StatusEffectType.Positive)
		{
			DeltaValue1 += Value2;
		}
	}
}
