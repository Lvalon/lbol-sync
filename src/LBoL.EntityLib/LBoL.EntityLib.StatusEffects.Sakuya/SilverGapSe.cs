using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class SilverGapSe : StatusEffect
{
	private Card duplicant;

	private IEnumerable<BattleAction> ReactOnAdded()
	{
		SelectHandInteraction interaction = new SelectHandInteraction(0, 1, Battle.HandZone)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		if (interaction.SelectedCards.Count > 0)
		{
			duplicant = interaction.SelectedCards[0];
			yield return new ExileCardAction(duplicant);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		React((LazySequencedReactor)ReactOnAdded);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			IEnumerable<Card> cards = Level.Times((int _) => duplicant.CloneBattleCard());
			yield return new AddCardsToDrawZoneAction(cards, DrawZoneTarget.Top);
		}
	}
}
