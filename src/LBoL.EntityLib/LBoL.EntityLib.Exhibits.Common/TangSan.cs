using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class TangSan : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter != 1)
		{
			yield break;
		}
		NotifyActivating();
		yield return new CastBlockShieldAction(Owner, Owner, Value1, 0);
		for (int i = 0; i < Value2; i++)
		{
			List<Card> list = Battle.HandZone.Where((Card card2) => card2.CanUpgrade && !card2.IsUpgraded).ToList();
			if (list.Count > 0)
			{
				Card card = list.Sample(GameRun.BattleRng);
				yield return new UpgradeCardAction(card);
			}
		}
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
