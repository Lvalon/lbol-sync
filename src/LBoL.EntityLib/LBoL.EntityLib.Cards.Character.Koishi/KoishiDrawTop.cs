using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiDrawTop : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		if (Battle.BattleShouldEnd || Battle.HandZone.Count == 0)
		{
			yield break;
		}
		SelectHandInteraction interaction = new SelectHandInteraction(Value2, Value2, Battle.HandZone)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		if (interaction.SelectedCards.Count <= 0)
		{
			yield break;
		}
		List<Card> list = interaction.SelectedCards.Where((Card card) => card.CanUpgradeAndPositive).ToList();
		if (list.Any())
		{
			yield return new UpgradeCardsAction(list);
		}
		foreach (Card selectedCard in interaction.SelectedCards)
		{
			yield return new MoveCardToDrawZoneAction(selectedCard, DrawZoneTarget.Top);
		}
	}
}
