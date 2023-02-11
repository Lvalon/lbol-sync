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
	private readonly List<Type> _types = new List<Type>
	{
		typeof(RedMogu),
		typeof(BlueMogu),
		typeof(GreenMogu),
		typeof(PurpleMogu)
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
		yield return new AddCardsToHandAction(interaction.SelectedCards);
	}
}
