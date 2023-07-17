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
public sealed class TwoBalls : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<YinyangCard> list = Library.CreateCards<YinyangCard>(Value1).ToList();
		if (Battle.Player.Shield > 0)
		{
			foreach (YinyangCard item in list)
			{
				item.DecreaseTurnCost(Mana);
			}
		}
		yield return new AddCardsToHandAction(list);
	}
}
