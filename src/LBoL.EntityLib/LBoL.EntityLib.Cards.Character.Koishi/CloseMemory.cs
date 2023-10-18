using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class CloseMemory : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		DrawManyCardAction drawAction = new DrawManyCardAction(Value1);
		yield return drawAction;
		IReadOnlyList<Card> drawnCards = drawAction.DrawnCards;
		if (drawnCards == null || drawnCards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in drawnCards)
		{
			item.IsEcho = true;
		}
	}
}
