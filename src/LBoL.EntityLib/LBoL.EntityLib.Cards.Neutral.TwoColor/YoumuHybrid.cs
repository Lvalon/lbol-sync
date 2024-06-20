using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class YoumuHybrid : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int num = SynergyAmount(consumingMana, ManaColor.White);
		int green = SynergyAmount(consumingMana, ManaColor.Green);
		if (num > 0)
		{
			if (IsUpgraded)
			{
				List<Card> cards = (from card in Battle.HandZone.Concat(Battle.DrawZoneToShow).Concat(Battle.DiscardZone)
					where card != this
					select card).ToList();
				SelectCardInteraction interaction = new SelectCardInteraction(0, num, cards)
				{
					Source = this
				};
				yield return new InteractionAction(interaction);
				IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
				if (selectedCards.Count > 0)
				{
					yield return new ExileManyCardAction(selectedCards);
				}
			}
			else
			{
				List<Card> cards2 = Battle.HandZone.Where((Card card) => card != this).ToList();
				SelectHandInteraction interaction2 = new SelectHandInteraction(0, num, cards2)
				{
					Source = this
				};
				yield return new InteractionAction(interaction2);
				IReadOnlyList<Card> selectedCards2 = interaction2.SelectedCards;
				if (selectedCards2.Count > 0)
				{
					yield return new ExileManyCardAction(selectedCards2);
				}
			}
		}
		if (green > 0)
		{
			yield return BuffAction<Graze>(green);
		}
	}
}
