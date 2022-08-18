using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class Shengyan : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs args)
	{
		if (args.DieSource == this && !args.Unit.HasStatusEffect<Servant>())
		{
			GameRun.GainMaxHp(Value1);
			yield return PerformAction.Sfx("Shengyan");
		}
	}
}
