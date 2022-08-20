using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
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
		List<Card> source = Battle.HandZone.Where((Card c) => !c.HasKeyword(Keyword.Purified)).ToList();
		List<Card> list = source.Where((Card c) => c.Cost.HasTrivial).ToList();
		List<Card> list2 = source.Where((Card c) => !c.Cost.HasTrivial).ToList();
		for (int num = 0; num < Level; num++)
		{
			if (list.Count > 0)
			{
				Card card = list.Sample(GameRun.BattleRng);
				card.NotifyActivating();
				card.SetKeyword(Keyword.Purified, value: true);
				list.Remove(card);
				continue;
			}
			if (list2.Count > 0)
			{
				Card card2 = list2.Sample(GameRun.BattleRng);
				card2.NotifyActivating();
				card2.SetKeyword(Keyword.Purified, value: true);
				list2.Remove(card2);
				continue;
			}
			break;
		}
	}
}
