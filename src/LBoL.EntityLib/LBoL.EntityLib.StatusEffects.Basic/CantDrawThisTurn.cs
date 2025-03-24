using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

public sealed class CantDrawThisTurn : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		ReactOwnerEvent(Owner.TurnEnded, OnTurnEnded);
		Highlight = true;
	}

	private void OnPredraw(CardEventArgs args)
	{
		NotifyActivating();
		args.CancelBy(this);
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
