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
	private int _sfxIndicator;

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		HandleOwnerEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			_sfxIndicator = 0;
		});
		BattleController battle = Battle;
		int followAttackFillerLevel = battle.FollowAttackFillerLevel + 1;
		battle.FollowAttackFillerLevel = followAttackFillerLevel;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Card.CardType == CardType.Attack)
		{
			if (_sfxIndicator <= 0)
			{
				yield return PerformAction.Sfx("电话铃声");
				_sfxIndicator = 4;
			}
			else
			{
				_sfxIndicator--;
			}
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
