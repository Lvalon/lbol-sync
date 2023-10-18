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
public sealed class LoveSeed : Card
{
	public ManaGroup TotalMana { get; set; } = ManaGroup.Greens(1);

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
				TotalMana += Mana;
				NotifyActivating();
			}
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new HealAction(Battle.Player, Battle.Player, Value1);
		yield return new GainManaAction(TotalMana);
	}
}
