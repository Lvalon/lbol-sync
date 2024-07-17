using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class FourFlan : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!IsCopy)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (!IsCopy)
		{
			List<Card> cards = new List<Card>();
			for (int i = 0; i < Value2; i++)
			{
				Card card = CloneBattleCard();
				card.SetTurnCost(Mana);
				card.IsExile = true;
				card.IsEthereal = true;
				cards.Add(card);
			}
			if (Zone == CardZone.Draw)
			{
				yield return PerformAction.ViewCard(this);
			}
			else
			{
				Debug.LogError("Triggering BattleStarted while not in draw zone");
			}
			yield return new AddCardsToDrawZoneAction(cards, DrawZoneTarget.Random);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			yield return BuffAction<Firepower>(Value1);
		}
	}
}
