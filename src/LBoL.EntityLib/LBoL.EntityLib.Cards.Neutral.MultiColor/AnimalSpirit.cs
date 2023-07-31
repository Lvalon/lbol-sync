using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

public sealed class AnimalSpirit : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IEnumerable<Card> enumerable;
		if (!IsUpgraded)
		{
			IEnumerable<Card> handZone = Battle.HandZone;
			enumerable = handZone;
		}
		else
		{
			enumerable = Battle.DrawZone.SampleMany(3, Battle.GameRun.BattleRng).Concat(Battle.HandZone);
		}
		foreach (Card item in enumerable)
		{
			List<int> list = new List<int>();
			if (!item.IsEcho && item.CardType != CardType.Tool)
			{
				list.Add(0);
			}
			if (!item.IsReplenish)
			{
				list.Add(1);
			}
			if (item.TurnCost.Amount > 0)
			{
				list.Add(2);
			}
			if (list.Count > 0)
			{
				switch (list.Sample(Battle.GameRun.BattleRng))
				{
				case 0:
					item.IsEcho = true;
					break;
				case 1:
					item.IsReplenish = true;
					break;
				case 2:
					item.SetTurnCost(Mana);
					break;
				}
			}
		}
		yield return null;
	}
}
