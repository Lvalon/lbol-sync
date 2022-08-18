using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class EternalMeekSe : StatusEffect
{
	[UsedImplicitly]
	public bool Trigger;

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnTurnStarted);
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs args)
	{
		if (Battle.HandZone.Count < 10)
		{
			Card[] array = Battle.GameRun.RollCards(Battle.GameRun.BattleRng, new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyAttack), 1);
			Card[] array2 = array;
			foreach (Card card in array2)
			{
				card.SetBaseCost(ManaGroup.Anys(card.Cost.Amount));
				yield return new AddCardsToHandAction(card);
			}
		}
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Trigger)
		{
			if (args.Card.Cost.MaxTrivialColorAmount == 0 && Battle.HandZone.Count < 10)
			{
				yield return new DrawManyCardAction(Level);
			}
		}
		else if (Level > 0 && args.Card.Cost.MaxTrivialColorAmount == 0 && Battle.HandZone.Count < 10)
		{
			yield return new DrawManyCardAction(Level - 1);
		}
		Trigger = true;
	}
}
