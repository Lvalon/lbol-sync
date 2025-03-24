using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Red;

public sealed class MeihongFireSe : StatusEffect
{
	private string GunName
	{
		get
		{
			if (Level <= 10)
			{
				return "无差别起火";
			}
			return "无差别起火B";
		}
	}

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
		ReactOwnerEvent(Battle.CardDrawn, OnCardDrawn);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Battle.EnemyGroup.Alives != null)
		{
			NotifyActivating();
			yield return new DamageAction(Owner, Battle.EnemyGroup.Alives, DamageInfo.Reaction(Level), GunName);
		}
	}

	private IEnumerable<BattleAction> OnCardDrawn(CardEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Battle.EnemyGroup.Alives != null)
		{
			CardType cardType = args.Card.CardType;
			if (cardType == CardType.Misfortune || cardType == CardType.Status)
			{
				NotifyActivating();
				yield return new DamageAction(Battle.Player, Battle.AllAliveEnemies, DamageInfo.Reaction(Level), GunName);
			}
		}
	}
}
