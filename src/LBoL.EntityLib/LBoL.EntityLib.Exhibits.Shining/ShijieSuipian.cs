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

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class ShijieSuipian : ShiningExhibit
{
	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		base.OnGain(player);
		List<Card> list = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.CardType != CardType.Misfortune).ToList();
		int num = Math.Min(list.Count, Value1);
		if (num != 0)
		{
			SelectCardInteraction interaction = new SelectCardInteraction(0, num, list)
			{
				Source = this,
				CanCancel = false
			};
			yield return GameRun.InteractionViewer.View(interaction);
			IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
			if (selectedCards.Count != 0)
			{
				GameRun.RemoveDeckCards(selectedCards, triggerVisual: true);
				Card[] cards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), selectedCards.Count);
				GameRun.AddDeckCards(cards, triggerVisual: true);
			}
		}
	}
}
