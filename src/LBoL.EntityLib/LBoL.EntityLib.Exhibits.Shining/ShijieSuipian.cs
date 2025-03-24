using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class ShijieSuipian : ShiningExhibit
{
	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		OnGain(player);
		List<Card> list = GameRun.BaseDeckWithoutUnremovable.Where((Card c) => c.CardType != CardType.Misfortune).ToList();
		int num = Math.Min(list.Count, Value1);
		if (num == 0)
		{
			yield break;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(0, num, list)
		{
			Source = this,
			CanCancel = false
		};
		yield return GameRun.InteractionViewer.View(interaction);
		IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
		if (selectedCards.Count != 0)
		{
			List<Card> list2 = new List<Card> { GameRun.RollTransformCard(GameRun.GameRunEventRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot)) };
			if (selectedCards.Count > 1)
			{
				list2.Add(GameRun.RollTransformCard(GameRun.GameRunEventRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot)));
			}
			if (selectedCards.Count > 2)
			{
				Debug.LogError("目前世界碎片只支持变化2张的情况");
			}
			GameRun.RemoveDeckCards(selectedCards, triggerVisual: false);
			GameRun.AddDeckCards(list2, triggerVisual: true);
			IsPermanentBlackout = true;
			Blackout = true;
		}
	}
}
