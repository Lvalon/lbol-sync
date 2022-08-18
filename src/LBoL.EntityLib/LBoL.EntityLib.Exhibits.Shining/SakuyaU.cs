using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class SakuyaU : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		Counter = Value2;
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Counter > 0)
		{
			NotifyActivating();
			yield return new DrawManyCardAction(Value1);
			int counter = Counter - 1;
			Counter = counter;
		}
	}
}
