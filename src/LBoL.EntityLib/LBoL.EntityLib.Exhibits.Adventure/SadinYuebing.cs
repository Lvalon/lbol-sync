using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class SadinYuebing : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		List<Card> list = Battle.HandZone.Where((Card c) => c.CanUpgradeAndPositive).ToList();
		if (list.Count > 0)
		{
			NotifyActivating();
			List<Card> list2 = list.Where((Card c) => c.Config.Colors.Count > 1).ToList();
			if (list2.Count > 0)
			{
				Card card = list2.Sample(GameRun.BattleRng);
				yield return new UpgradeCardAction(card);
			}
			else
			{
				Card card2 = list.Sample(GameRun.BattleRng);
				yield return new UpgradeCardAction(card2);
			}
		}
	}
}
