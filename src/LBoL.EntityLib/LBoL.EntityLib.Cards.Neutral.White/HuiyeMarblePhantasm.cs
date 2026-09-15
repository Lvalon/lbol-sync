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

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class HuiyeMarblePhantasm : Card
{
	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return pooledMana;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int num = consumingMana.Amount;
		List<Card> list = new List<Card>();
		while (list.Count < Value1 && num >= 0)
		{
			int a = num;
			num--;
			list.AddRange(Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), Value1 - list.Count, (CardConfig config) => config.Cost.Amount == a));
		}
		if (list.Count > 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			selectedCard.SetTurnCost(Mana);
			selectedCard.IsEthereal = true;
			selectedCard.IsExile = true;
			yield return new AddCardsToHandAction(selectedCard);
		}
		else
		{
			yield return PerformAction.Chat(Battle.Player, "ErrorChat.NoCardByMama".LocalizeWithChar(GameRun), 3f);
		}
	}
}
