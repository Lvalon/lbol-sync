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
public sealed class Zijing : Exhibit
{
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
	}
}
