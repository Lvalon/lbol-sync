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
public sealed class DropToKnife : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = Battle.HandZone.Where((Card card) => !card.IsRetain && !card.IsTempRetain).ToList();
		int count = list.Count;
		if (count > 0)
		{
			yield return new DiscardManyAction(list);
			yield return new AddCardsToHandAction(Library.CreateCards<Knife>(count));
		}
	}
}
