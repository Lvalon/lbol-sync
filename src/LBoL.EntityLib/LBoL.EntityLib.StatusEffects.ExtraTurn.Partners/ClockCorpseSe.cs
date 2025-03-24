using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn.Partners;

[UsedImplicitly]
public sealed class ClockCorpseSe : ExtraTurnPartner
{
	protected override void OnAdded(Unit unit)
	{
		ThisTurnActivating = false;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			if (Battle.Player.IsExtraTurn && !Battle.Player.IsSuperExtraTurn && Battle.Player.GetStatusEffectExtend<ExtraTurnPartner>() == this)
			{
				ThisTurnActivating = true;
			}
		});
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	private void OnPredraw(CardEventArgs args)
	{
		if (ThisTurnActivating && args.Cause != ActionCause.TurnStart && (args.Cause != ActionCause.Card || !(args.ActionSource is Card { IsReplenish: not false }) || Battle.Player.IsInTurn))
		{
			args.CancelBy(this);
			NotifyActivating();
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnded(UnitEventArgs args)
	{
		if (ThisTurnActivating)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
