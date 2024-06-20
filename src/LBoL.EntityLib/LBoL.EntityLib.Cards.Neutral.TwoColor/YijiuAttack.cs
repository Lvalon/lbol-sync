using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class YijiuAttack : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.DamageDealt, OnPlayerDamageDealt);
	}

	private IEnumerable<BattleAction> OnPlayerDamageDealt(DamageEventArgs args)
	{
		if (args.ActionSource == this && args.Kill)
		{
			yield return new ExileCardAction(this);
			yield return BuffAction<Invincible>(0, Value1);
		}
	}
}
