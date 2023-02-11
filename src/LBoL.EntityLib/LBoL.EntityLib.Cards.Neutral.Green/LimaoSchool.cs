using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class LimaoSchool : Card
{
	private readonly List<Type> _types = new List<Type>
	{
		typeof(MorphBird),
		typeof(MorphDog),
		typeof(MorphFrog),
		typeof(MorphMan)
	};

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		_types.Shuffle(GameRun.BattleCardRng);
		for (int i = 0; i < Value1; i++)
		{
			list.Add(Library.CreateCard(_types[i]));
		}
		SelectCardInteraction interaction = new SelectCardInteraction(Value2, Value2, list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		foreach (Card selectedCard in interaction.SelectedCards)
		{
			yield return TakeEffect(selectedCard);
		}
	}

	private BattleAction TakeEffect(Card card)
	{
		if (!(card is MorphBird))
		{
			if (!(card is MorphDog))
			{
				if (!(card is MorphFrog))
				{
					if (card is MorphMan)
					{
						return new GainPowerAction(card.Value1);
					}
					return null;
				}
				GameRun.GainMaxHp(card.Value1);
				return null;
			}
			return BuffAction<Firepower>(card.Value1);
		}
		return BuffAction<Graze>(card.Value1);
	}
}
