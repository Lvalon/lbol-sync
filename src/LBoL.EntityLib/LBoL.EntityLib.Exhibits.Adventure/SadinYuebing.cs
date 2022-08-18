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
		NotifyActivating();
		List<Card> source = Battle.HandZone.Where((Card c) => c.CanUpgradeAndPositive).ToList();
		List<Card> multis = source.Where((Card c) => c.Config.Colors.Count > 1).ToList();
		List<Card> monos = source.Where((Card c) => c.Config.Colors.Count < 2).ToList();
		if (multis.Count > 0)
		{
			Card card = multis.Sample(GameRun.BattleRng);
			yield return new UpgradeCardAction(card);
			multis.Remove(card);
		}
		else if (monos.Count > 0)
		{
			Card card = monos.Sample(GameRun.BattleRng);
			yield return new UpgradeCardAction(card);
			monos.Remove(card);
		}
		else
		{
			yield return null;
		}
	}
}
