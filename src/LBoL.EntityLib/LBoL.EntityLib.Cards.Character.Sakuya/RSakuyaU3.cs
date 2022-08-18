using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class RSakuyaU3 : Card
{
	private int guestCount;

	public int totalSelection;

	protected override void OnEnterBattle(BattleController battle)
	{
		guestCount = 0;
		totalSelection = Value1;
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.Config.Owner != Battle?.GameRun.Player.Id || (args.Card.Config.Owner == null && args.Card.Config.Type == CardType.Skill))
		{
			guestCount++;
			totalSelection = Value1 + guestCount;
			NotifyChanged();
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] array = Battle.GameRun.RollCards(Battle.GameRun.BattleRng, new CardWeightTable(RarityWeightTable.BattleCard, new OwnerWeightTable(0f, 1f, 1f, 1f), CardTypeWeightTable.OnlySkill), totalSelection);
		if (IsUpgraded)
		{
			Card[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Upgrade();
			}
		}
		SelectCardInteraction interaction = new SelectCardInteraction(1, 1, array)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		foreach (Card selectedCard in interaction.SelectedCards)
		{
			selectedCard.SetTurnCost(ManaGroup.Anys(0));
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
