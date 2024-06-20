using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class QiangweiDiyuSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardDrawn, OnCardDrawn);
		ReactOwnerEvent(Battle.CardsAddedToHand, OnCardsAddedToHand);
	}

	private IEnumerable<BattleAction> OnCardDrawn(CardEventArgs args)
	{
		if (args.Card.IsBasic)
		{
			yield return new DamageAction(Battle.Player, Battle.RandomAliveEnemy, DamageInfo.Reaction(Count));
			Count += Level;
		}
	}

	private IEnumerable<BattleAction> OnCardsAddedToHand(CardsEventArgs args)
	{
		for (int i = 0; i < args.Cards.Count((Card c) => c.IsBasic); i++)
		{
			yield return new DamageAction(Battle.Player, Battle.RandomAliveEnemy, DamageInfo.Reaction(Count));
			Count += Level;
		}
	}
}
