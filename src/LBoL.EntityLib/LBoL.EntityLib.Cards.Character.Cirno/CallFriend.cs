using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CallFriend : Card
{
	private List<Card> FairySupportCards
	{
		get
		{
			List<Card> list = new List<Card>();
			if (Battle.TurnMana.HasColor(ManaColor.Green))
			{
				list.Add(Library.CreateCard<FairySupportDaiyo>());
				list.Add(Library.CreateCard<FairySupportLarva>());
				list.Add(Library.CreateCard<FairySupportLily>());
			}
			if (Battle.TurnMana.HasColor(ManaColor.Red))
			{
				list.Add(Library.CreateCard<FairySupportSunny>());
				list.Add(Library.CreateCard<FairySupportClown>());
			}
			if (Battle.TurnMana.HasColor(ManaColor.Black))
			{
				list.Add(Library.CreateCard<FairySupportStar>());
			}
			if (Battle.TurnMana.HasColor(ManaColor.White))
			{
				list.Add(Library.CreateCard<FairySupportLuna>());
			}
			return list;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Graze>(Value1);
		List<Card> fairySupportCards = FairySupportCards;
		fairySupportCards.AsEnumerable().SampleManyOrAll(Value2, Battle.GameRun.CardRng);
		if (fairySupportCards.Count > 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(fairySupportCards)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
