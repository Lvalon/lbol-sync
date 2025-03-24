using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class DuplicateFollower : Card
{
	protected override string GetBaseDescription()
	{
		if (!IsCopy)
		{
			return base.GetBaseDescription();
		}
		return GetExtraDescription1;
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd && !IsCopy)
		{
			List<Card> cards = new List<Card>();
			for (int i = 0; i < Value1; i++)
			{
				Card item = CloneBattleCard();
				cards.Add(item);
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
			yield return new GainManaAction(Mana);
		}
	}
}
