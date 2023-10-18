using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class TaoqiQiangwei : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Zone == CardZone.Hand)
		{
			int num = Battle.HandZone.IndexOf(this);
			int handIndexWhenPlaying = args.Card.HandIndexWhenPlaying;
			if (num == handIndexWhenPlaying || num == handIndexWhenPlaying - 1)
			{
				DecreaseBaseCost(ManaGroup.Anys(1));
				NotifyActivating();
			}
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return new DrawManyCardAction(Value1);
	}
}
