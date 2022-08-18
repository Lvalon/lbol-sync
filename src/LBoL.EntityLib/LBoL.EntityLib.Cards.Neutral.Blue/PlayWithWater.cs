using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class PlayWithWater : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		List<Card> list = Battle.HandZone.ToList();
		if (list.Count > 1)
		{
			SelectHandInteraction interaction = new SelectHandInteraction(1, 1, list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			yield return new DiscardAction(interaction.SelectedCards[0]);
		}
		else if (list.Count == 1)
		{
			yield return new DiscardAction(list[0]);
		}
	}
}
