using JetBrains.Annotations;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class SakuyaU : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		Counter = Value2;
		Battle.DrawCardCount += Value1;
		HandleBattleEvent(Owner.TurnStarting, OnPlayerTurnStarting);
		HandleBattleEvent(Owner.TurnStarted, OnPlayerTurnStarted);
	}

	private void OnPlayerTurnStarting(UnitEventArgs args)
	{
		if (Counter == 0 && Battle.Player.IsExtraTurn)
		{
			Battle.DrawCardCount += Value1;
		}
	}

	private void OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Counter > 0 && !Battle.Player.IsExtraTurn)
		{
			int counter = Counter - 1;
			Counter = counter;
			if (Counter == 0)
			{
				Battle.DrawCardCount -= Value1;
			}
		}
		else if (Counter == 0 && Battle.Player.IsExtraTurn)
		{
			Battle.DrawCardCount -= Value1;
		}
	}

	protected override void OnLeaveBattle()
	{
		if (Counter > 0)
		{
			Counter = 0;
			Battle.DrawCardCount -= Value1;
		}
	}
}
