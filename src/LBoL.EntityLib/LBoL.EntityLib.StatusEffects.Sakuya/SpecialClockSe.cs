using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class SpecialClockSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd || Battle.HandZone.Count == 0)
		{
			yield break;
		}
		NotifyActivating();
		SelectHandInteraction interaction = new SelectHandInteraction(0, Level, Battle.HandZone)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		IReadOnlyList<Card> cards = interaction.SelectedCards;
		if (cards.Count > 0)
		{
			yield return new DiscardManyAction(cards);
			if (Battle.DrawAfterDiscard > 0)
			{
				int drawAfterDiscard = Battle.DrawAfterDiscard;
				Battle.DrawAfterDiscard = 0;
				yield return new DrawManyCardAction(drawAfterDiscard);
			}
			yield return new DrawManyCardAction(cards.Count);
		}
	}
}
