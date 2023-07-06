using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class StartEthereal : JadeBox
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private void OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter != 1)
		{
			return;
		}
		foreach (Card item in Battle.HandZone)
		{
			item.IsEthereal = true;
		}
	}
}
