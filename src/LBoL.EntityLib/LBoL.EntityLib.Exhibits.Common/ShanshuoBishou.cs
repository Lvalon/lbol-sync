using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ShanshuoBishou : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.Player.TurnCounter != 1)
		{
			yield break;
		}
		NotifyActivating();
		IReadOnlyList<Card> handZone = Battle.HandZone;
		int count = handZone.Count;
		SelectHandInteraction interaction = new SelectHandInteraction(0, count, handZone)
		{
			Source = this,
			CanCancel = false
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
		Blackout = true;
	}
}
