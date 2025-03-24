using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.White;

public sealed class MoonWorldSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarted, OnTurnStarted);
	}

	private void OnTurnStarted(UnitEventArgs args)
	{
		int i = 0;
		bool flag = false;
		for (; i < Level; i++)
		{
			List<Card> list = Battle.HandZone.Where((Card card3) => !card3.IsPurified && card3.Cost.HasTrivialOrHybrid).ToList();
			if (list.Count > 0)
			{
				Card card = list.Sample(GameRun.BattleRng);
				card.NotifyActivating();
				card.IsPurified = true;
				if (!flag)
				{
					NotifyActivating();
					flag = true;
				}
				continue;
			}
			List<Card> list2 = Battle.HandZone.Where((Card card3) => !card3.IsPurified).ToList();
			if (list2.Count > 0)
			{
				Card card2 = list2.Sample(GameRun.BattleRng);
				card2.NotifyActivating();
				card2.IsPurified = true;
				if (!flag)
				{
					NotifyActivating();
					flag = true;
				}
				continue;
			}
			break;
		}
	}
}
