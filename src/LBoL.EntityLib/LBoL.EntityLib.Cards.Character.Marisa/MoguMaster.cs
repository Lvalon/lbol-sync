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

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class MoguMaster : Card
{
	private readonly List<Type> _moguTypes = new List<Type>
	{
		typeof(RedMogu),
		typeof(BlueMogu),
		typeof(GreenMogu),
		typeof(PurpleMogu)
	};

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		_moguTypes.Shuffle(GameRun.BattleCardRng);
		List<Card> list = new List<Card>();
		for (int i = 0; i < Value1; i++)
		{
			list.Add(Library.CreateCard(_moguTypes[i]));
		}
		if (Value2 == 1)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			yield return new AddCardsToHandAction(interaction.SelectedCard);
		}
		else
		{
			SelectCardInteraction interaction2 = new SelectCardInteraction(Value2, Value2, list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction2);
			yield return new AddCardsToHandAction(interaction2.SelectedCards);
		}
	}
}
