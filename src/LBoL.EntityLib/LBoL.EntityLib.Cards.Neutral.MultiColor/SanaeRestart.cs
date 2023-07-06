using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class SanaeRestart : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		List<Card> list = Battle.HandZone.Concat(Battle.DiscardZone).ToList();
		foreach (Card item in list)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Top);
		}
		yield return new ReshuffleAction();
		yield return new DrawManyCardAction(Value1);
		if (Value2 <= 0)
		{
			yield break;
		}
		IReadOnlyList<Card> drawZoneIndexOrder = Battle.DrawZoneIndexOrder;
		if (drawZoneIndexOrder.Count <= 0)
		{
			yield break;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(Value2, Value2, drawZoneIndexOrder)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
		if (selectedCards == null || selectedCards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item2 in selectedCards)
		{
			yield return new MoveCardAction(item2, CardZone.Hand);
		}
	}
}
