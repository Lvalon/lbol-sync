using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class FixBook : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Owner.IsInTurn && args.Card.CardType == CardType.Tool)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}

	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		OnGain(player);
		Card[] shopToolCards = GameRun.CurrentStage.GetShopToolCards(Value1);
		if (shopToolCards.Length != 0)
		{
			GameRun.UpgradeNewDeckCardOnFlags(shopToolCards);
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(shopToolCards, hasSlideInAnimation: true, isAddCardToDeck: true, canSkip: true)
			{
				Source = this
			};
			yield return GameRun.InteractionViewer.View(interaction);
			Card selectedCard = interaction.SelectedCard;
			if (selectedCard != null)
			{
				GameRun.AddDeckCard(selectedCard, triggerVisual: true, new VisualSourceData
				{
					SourceType = VisualSourceType.CardSelect
				});
			}
		}
	}
}
