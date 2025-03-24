using System;
using System.Collections;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class HouhuMen : ShiningExhibit
{
	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		base.OnGain(player);
		int num = Math.Min(GameRun.BaseDeck.Count((Card c) => !c.Unremovable), Value1);
		if (num > 0)
		{
			SelectCardInteraction interaction = new SelectCardInteraction(num, num, GameRun.BaseDeckWithoutUnremovable)
			{
				Source = this,
				CanCancel = false
			};
			yield return GameRun.InteractionViewer.View(interaction);
			GameRun.RemoveDeckCards(interaction.SelectedCards);
		}
		IsPermanentBlackout = true;
		Blackout = true;
	}
}
