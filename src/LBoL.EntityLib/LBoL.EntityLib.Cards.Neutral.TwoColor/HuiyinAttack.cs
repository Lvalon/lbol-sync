using System.Collections.Generic;
using System.Linq;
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
	public override bool DiscardCard => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		List<Card> list = Battle.HandZone.ToList();
		if (list.Count > 0)
		{
			SelectHandInteraction interaction = new SelectHandInteraction(0, Value1, list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			IReadOnlyList<Card> cards = interaction.SelectedCards;
			if (cards.Count > 0)
			{
				yield return new DiscardManyAction(cards);
				yield return new DrawManyCardAction(cards.Count);
			}
		}
	}
}
