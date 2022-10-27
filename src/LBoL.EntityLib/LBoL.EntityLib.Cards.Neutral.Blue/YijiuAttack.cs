using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class YijiuAttack : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs args)
	{
		if (args.DieSource == this)
		{
			yield return new ExileCardAction(this);
			yield return BuffAction<Invincible>(0, Value1);
		}
	}
}
