using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class Start50 : JadeBox
{
	protected override void OnGain(GameRunController gameRun)
	{
		gameRun.RemoveGamerunInitialCards();
		for (int i = 0; i < Value1; i++)
		{
			Card[] cards = gameRun.RollCards(gameRun.CardRng, new CardWeightTable(RarityWeightTable.EnemyCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 1);
			gameRun.AddDeckCards(cards);
		}
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		yield return ConvertManaAction.PhilosophyRandomMana(Battle.BattleMana, 1, GameRun.BattleRng);
	}
}
