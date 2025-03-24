using System.Collections;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Modaoshu : Exhibit
{
	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		OnGain(player);
		Card[] array = GameRun.RollCards(GameRun.CardRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.OnlyNeutral, CardTypeWeightTable.CanBeLoot), Value1);
		if (array.Length != 0)
		{
			GameRun.UpgradeNewDeckCardOnFlags(array);
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(array, hasSlideInAnimation: true, isAddCardToDeck: true, canSkip: true)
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
		IsPermanentBlackout = true;
		Blackout = true;
	}
}
