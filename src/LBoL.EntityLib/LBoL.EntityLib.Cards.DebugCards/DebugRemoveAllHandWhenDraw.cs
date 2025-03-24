using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.DebugCards;

[UsedImplicitly]
public sealed class DebugRemoveAllHandWhenDraw : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		List<Card> list = Battle.HandZone.ToList();
		foreach (Card item in list)
		{
			if (item.Battle != null)
			{
				yield return new RemoveCardAction(item);
			}
		}
	}
}
