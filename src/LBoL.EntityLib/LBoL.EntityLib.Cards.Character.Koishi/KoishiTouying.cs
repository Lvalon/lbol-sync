using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiTouying : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), Value1, (CardConfig config) => config.Cost.Amount >= Value2);
		if (array.Length != 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(array)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			selectedCard.IsReplenish = true;
			selectedCard.IsEthereal = true;
			selectedCard.IsExile = true;
			yield return new AddCardsToDrawZoneAction(new Card[1] { selectedCard }, DrawZoneTarget.Top);
		}
	}
}
