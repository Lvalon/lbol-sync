using System;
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
using LBoL.EntityLib.Cards.Neutral.TwoColor;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class MingzhuAntou : Card
{
	private readonly List<Type> _types = new List<Type>
	{
		typeof(YinyangCard),
		typeof(ShuihuoCard),
		typeof(FengleiCard),
		typeof(ShanyuCard)
	};

	protected override ManaGroup AdditionalCost => Mana * -YinyangCount;

	private int YinyangCount
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.EnumerateAllCards().Count((Card card) => card is YinyangCardBase);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			List<Card> list = new List<Card>();
			_types.Shuffle(GameRun.BattleCardRng);
			for (int i = 0; i < Value1; i++)
			{
				list.Add(Library.CreateCard(_types[i]));
			}
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
