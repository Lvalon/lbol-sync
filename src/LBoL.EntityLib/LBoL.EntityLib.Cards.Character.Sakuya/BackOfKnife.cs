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
	[UsedImplicitly]
	public int IncreasedDamage
	{
		get
		{
			if (Battle != null)
			{
				return Battle.ExileZone.Count((Card c) => c is Knife) * Value1;
			}
			return 0;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		GroupOfKnife groupOfKnife = Library.CreateCard<GroupOfKnife>();
		List<Card> knifes = Battle.ExileZone.Where((Card card) => card is Knife).ToList();
		groupOfKnife.DeltaDamage = IncreasedDamage;
		yield return new AddCardsToHandAction(groupOfKnife);
		foreach (Card item in knifes)
		{
			yield return new RemoveCardAction(item);
		}
	}
}
