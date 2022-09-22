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
public sealed class QinggeManwu : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> upgraded = null;
		DrawManyCardAction drawAction = new DrawManyCardAction(Value1);
		yield return drawAction;
		IReadOnlyList<Card> drawnCards = drawAction.DrawnCards;
		if (drawnCards != null && drawnCards.Count > 0)
		{
			upgraded = drawnCards.Where((Card card) => card.IsUpgraded).ToList();
			List<Card> list = drawnCards.Where((Card card) => card.CanUpgradeAndPositive).ToList();
			if (list.Count > 0)
			{
				yield return new UpgradeCardsAction(list);
			}
		}
		if (Value2 <= 0 || upgraded == null || upgraded.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in upgraded)
		{
			item.NotifyActivating();
		}
		yield return new CastBlockShieldAction(Battle.Player, new ShieldInfo(Value2 * upgraded.Count), BlockShieldType.Direct, cast: false);
	}
}
