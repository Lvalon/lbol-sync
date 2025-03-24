using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class TianwenWangyuanjing : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			NotifyActivating();
			yield return new AddCardsToHandAction(Library.CreateCards<Astrology>(Value1));
			Blackout = true;
		}
	}
}
