using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.DebugCards;

[UsedImplicitly]
public sealed class DebugUpgradeAllZone : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = Battle.DrawZone.Where((Card card) => card.CanUpgrade).Take(Value1).ToList();
		if (list.Any())
		{
			yield return new UpgradeCardsAction(list);
		}
		list = Battle.DiscardZone.Where((Card card) => card.CanUpgrade).Take(Value1).ToList();
		if (list.Any())
		{
			yield return new UpgradeCardsAction(list);
		}
		list = Battle.ExileZone.Where((Card card) => card.CanUpgrade).Take(Value1).ToList();
		if (list.Any())
		{
			yield return new UpgradeCardsAction(list);
		}
	}
}
