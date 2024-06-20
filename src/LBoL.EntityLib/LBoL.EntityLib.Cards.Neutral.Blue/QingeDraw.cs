using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class QingeDraw : Card
{
	public override bool DiscardCard => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		DrawManyCardAction drawAction = new DrawManyCardAction(Value1);
		yield return drawAction;
		IReadOnlyList<Card> drawnCards = drawAction.DrawnCards;
		List<Card> list = new List<Card>();
		foreach (Card item in drawnCards)
		{
			if (item.Zone == CardZone.Hand && (item.Cost.Amount > 1 || item.IsForbidden))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			yield return new DiscardManyAction(list);
		}
	}
}
