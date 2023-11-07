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
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.ExtraTurn.Partners;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class HuiyeTime : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this && !hand.IsTempRetain && !hand.IsRetain && !hand.Summoned).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, Value1, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IReadOnlyList<Card> readOnlyList = ((SelectHandInteraction)precondition)?.SelectedCards;
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			foreach (Card item in readOnlyList)
			{
				if (!item.IsRetain && !item.Summoned)
				{
					item.IsTempRetain = true;
				}
			}
		}
		yield return PerformAction.Effect(Battle.Player, "ExtraTime");
		yield return PerformAction.Sfx("ExtraTurnLaunch");
		yield return PerformAction.Animation(Battle.Player, "spell", 1.6f);
		yield return BuffAction<ExtraTurn>(1);
		yield return BuffAction<HuiyeTimeSe>(0, 0, Value1);
		yield return new RequestEndPlayerTurnAction();
	}
}
