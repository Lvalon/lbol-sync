using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class Curiosity : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.CardPlayed, OnCardPlayed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.Player.IsInTurn && args.Card.CardType == CardType.Ability)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Level);
		}
	}

	private IEnumerable<BattleAction> OnCardPlayed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Ability)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Level);
		}
	}
}
