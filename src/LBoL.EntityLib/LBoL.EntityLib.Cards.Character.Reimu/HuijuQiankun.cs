using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class HuijuQiankun : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> cards = Battle.HandZone.Where((Card card) => card != this).ToList();
		int count = cards.Count;
		YinyangCard yinyang = Library.CreateCard<YinyangCard>();
		yield return new AddCardsToHandAction(yinyang);
		if (count > 0)
		{
			yield return new ExileManyCardAction(cards);
			yinyang.DeltaDamage += Value1 * count;
			yinyang.DeltaShield += Value2 * count;
		}
	}
}
