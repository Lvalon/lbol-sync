using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class ScryAction : EventBattleAction<ScryEventArgs>
{
	public ScryAction(ScryInfo info)
	{
		Args = new ScryEventArgs
		{
			ScryInfo = info
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("Scrying", Args, Battle.Scrying);
		int num = Math.Min(Args.ScryInfo.Count, Battle.DrawZone.Count);
		if (num <= 0)
		{
			yield break;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(0, num, sortable: false, Battle.DrawZone.Take(num), SelectedCardHandling.Keep)
		{
			Source = Source
		};
		yield return CreatePhase("Select", () =>
		{
			React(new InteractionAction(interaction));
		});
		IReadOnlyList<Card> selected = interaction.SelectedCards;
		if (selected.Count > 0)
		{
			yield return CreatePhase("MoveToDiscard", () =>
			{
				foreach (Card item in selected)
				{
					React(new MoveCardAction(item, CardZone.Discard));
				}
			});
		}
		yield return CreateEventPhase("Scried", Args, Battle.Scried);
	}
}
