using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class AizheHongshi : ShiningExhibit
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
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Value1);
			yield return new AddCardsToDiscardAction(Library.CreateCards<Riguang>(Value2));
			Blackout = true;
		}
	}
}
