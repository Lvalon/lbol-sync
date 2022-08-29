using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class BackOfKnife : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		GroupOfKnife groupOfKnife = Library.CreateCard<GroupOfKnife>();
		List<Card> knifes = Battle.ExileZone.Where((Card card) => card is Knife).ToList();
		groupOfKnife.DeltaDamage = knifes.Count * Value1;
		yield return new AddCardsToHandAction(groupOfKnife);
		foreach (Card item in knifes)
		{
			yield return new RemoveCardAction(item);
		}
	}
}
