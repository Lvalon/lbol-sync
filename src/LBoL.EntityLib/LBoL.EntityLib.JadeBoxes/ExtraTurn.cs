using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class ExtraTurn : JadeBox
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		int turnCounter = Battle.Player.TurnCounter;
		if (turnCounter > 1 && (turnCounter - 1) % Value1 == 0)
		{
			ExtraTurnEveryone extraTurnEveryone = Library.CreateCard<ExtraTurnEveryone>();
			extraTurnEveryone.SetBaseCost(ManaGroup.Empty);
			yield return new AddCardsToHandAction(extraTurnEveryone);
		}
	}
}
