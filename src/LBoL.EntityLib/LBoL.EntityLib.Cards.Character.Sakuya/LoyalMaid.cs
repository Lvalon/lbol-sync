using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class LoyalMaid : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		if (Battle.Player.IsExtraTurn && Zone == CardZone.Discard)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
			SetTurnCost(Mana);
		}
	}
}
