using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class PrismriverAll : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		if (Value1 > 0)
		{
			yield return new DrawManyCardAction(Value1);
		}
		yield return BuffAction<PrismriverSe>();
		List<Card> cards = new List<Card>
		{
			Library.CreateCard<Riguang>(),
			Library.CreateCard<Yueguang>(),
			Library.CreateCard<Xingguang>()
		};
		yield return new AddCardsToDiscardAction(cards);
	}
}
