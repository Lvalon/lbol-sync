using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class RemiliaFate : Card
{
	public override bool DiscardCard => true;

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IReadOnlyList<Card> readOnlyList = ((SelectHandInteraction)precondition)?.SelectedCards;
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			yield return new DiscardManyAction(readOnlyList);
		}
		if (Battle.DrawZone.Count <= 0)
		{
			yield break;
		}
		int max = (IsUpgraded ? 5 : 3);
		int i;
		for (i = 1; i <= max; i++)
		{
			if (Battle.DrawZone.Count == 0)
			{
				break;
			}
			if (Battle.HandZone.Count == Battle.MaxHand)
			{
				break;
			}
			List<Card> list = Battle.DrawZone.Where((Card card2) => !card2.IsForbidden && card2.ConfigCost.Amount == i).ToList();
			if (list.Count > 0)
			{
				Card card = list.Sample(BattleRng);
				yield return new MoveCardAction(card, CardZone.Hand);
			}
		}
	}
}
