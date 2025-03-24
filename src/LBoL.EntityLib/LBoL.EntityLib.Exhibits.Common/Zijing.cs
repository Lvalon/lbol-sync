using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(ZijingWeighter))]
public sealed class Zijing : Exhibit
{
	private class ZijingWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.CurrentStage.Level <= 1 && gameRun.CurrentStation.Level <= 5)
			{
				return 0f;
			}
			return 1f;
		}
	}

	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		int num = Value1;
		IReadOnlyList<Card> baseDeck = GameRun.BaseDeck;
		if (num > baseDeck.Count)
		{
			Debug.LogError($"{DebugName}: Cannot select {num} cards (has {baseDeck.Count})");
			if (baseDeck.Count == 0)
			{
				yield break;
			}
			num = baseDeck.Count;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(num, num, baseDeck)
		{
			Source = this,
			CanCancel = false
		};
		yield return GameRun.InteractionViewer.View(interaction);
		Card[] cards = interaction.SelectedCards.Select((Card card) => card.Clone()).ToArray();
		GameRun.AddDeckCards(cards);
		IsPermanentBlackout = true;
		Blackout = true;
	}
}
