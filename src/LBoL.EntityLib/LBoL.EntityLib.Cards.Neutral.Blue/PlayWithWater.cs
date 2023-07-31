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
	public override bool DiscardCard => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		List<Card> list = Battle.HandZone.ToList();
		if (IsUpgraded)
		{
			if (list.Count > 0)
			{
				SelectHandInteraction interaction = new SelectHandInteraction(0, 1, Battle.HandZone)
				{
					Source = this
				};
				yield return new InteractionAction(interaction);
				Card card = interaction.SelectedCards.FirstOrDefault();
				if (card != null)
				{
					yield return new DiscardAction(card);
				}
			}
		}
		else if (list.Count > 1)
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
