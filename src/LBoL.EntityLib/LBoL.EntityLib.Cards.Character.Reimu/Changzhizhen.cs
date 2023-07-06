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
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectRemoved, StatusEffectRemoved);
		ReactBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private void StatusEffectRemoved(StatusEffectEventArgs args)
	{
		if (Zone == CardZone.Hand && args.Effect.Type == StatusEffectType.Positive)
		{
			DeltaValue1 += Value2;
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand)
		{
			EnemyUnit randomEnemy = Battle.EnemyGroup.Alives.SampleOrDefault(Battle.GameRun.BattleRng);
			if (randomEnemy != null)
			{
				NotifyActivating();
				yield return PerformAction.Effect(randomEnemy, "Changzhi", 0f, "ReimuBoundaryHit", 0f, PerformAction.EffectBehavior.PlayOneShot, 0.3f);
				yield return new DamageAction(Battle.Player, randomEnemy, DamageInfo.Reaction(Value1));
			}
		}
	}
}
