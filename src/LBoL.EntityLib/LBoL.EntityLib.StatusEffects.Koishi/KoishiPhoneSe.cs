using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class KoishiPhoneSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		BattleController battle = Battle;
		int followAttackFillerLevel = battle.FollowAttackFillerLevel + 1;
		battle.FollowAttackFillerLevel = followAttackFillerLevel;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Card.CardType == CardType.Attack)
		{
			yield return new FollowAttackAction(args.Selector, Level);
		}
	}

	protected override void OnRemoved(Unit unit)
	{
		BattleController battle = Battle;
		int followAttackFillerLevel = battle.FollowAttackFillerLevel - 1;
		battle.FollowAttackFillerLevel = followAttackFillerLevel;
	}
}
