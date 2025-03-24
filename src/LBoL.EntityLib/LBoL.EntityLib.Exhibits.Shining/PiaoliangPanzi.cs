using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class PiaoliangPanzi : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			NotifyActivating();
			Card[] cards = Battle.HandZone.Where((Card c) => c.CanUpgrade).ToList().SampleManyOrAll(Value1, GameRun.BattleRng);
			yield return new UpgradeCardsAction(cards);
			Blackout = true;
		}
	}
}
