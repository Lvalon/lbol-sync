using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class HuiyinAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			SelectHandInteraction interaction = new SelectHandInteraction(0, Value1, Battle.HandZone)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
			if (selectedCards.Count > 0)
			{
				yield return new DiscardManyAction(selectedCards);
			}
		}
	}
}
