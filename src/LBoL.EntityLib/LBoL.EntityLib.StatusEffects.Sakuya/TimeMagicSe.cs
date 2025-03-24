using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class TimeMagicSe : StatusEffect
{
	public ManaGroup Mana { get; set; } = ManaGroup.Anys(3);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd || !Battle.Player.IsExtraTurn)
		{
			yield break;
		}
		NotifyActivating();
		Card[] cards = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.NonCommon, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Limit, (CardConfig config) => config.Id != "TimeMagic");
		SelectCardInteraction interaction = new SelectCardInteraction(0, Level, cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
		if (selectedCards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in selectedCards)
		{
			item.IsEthereal = true;
			item.IsExile = true;
			item.SetBaseCost(ManaGroup.Anys(item.ConfigCost.Amount));
			item.DecreaseTurnCost(Mana);
		}
		yield return new AddCardsToHandAction(selectedCards);
	}
}
