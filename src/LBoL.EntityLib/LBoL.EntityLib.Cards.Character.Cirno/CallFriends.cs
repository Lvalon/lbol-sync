using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Character.Cirno.Friend;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CallFriends : Card
{
	private readonly List<Type> _types = new List<Type>
	{
		typeof(SunnyFriend),
		typeof(LunaFriend),
		typeof(StarFriend),
		typeof(ClownpieceFriend)
	};

	public override bool UpgradeReplaceImage => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> cards = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyFriend), Value1, (CardConfig config) => config.Cost.Amount < 5).ToList();
		if (IsUpgraded)
		{
			List<Type> list = _types.Where((Type type) => cards.All((Card card) => card.GetType() != type)).ToList();
			if (list.Count > 0)
			{
				list.Shuffle(GameRun.BattleRng);
				cards.Add(Library.CreateCard(list.First()));
			}
		}
		foreach (Card item in cards)
		{
			item.Summon();
		}
		if (cards.Count > 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
