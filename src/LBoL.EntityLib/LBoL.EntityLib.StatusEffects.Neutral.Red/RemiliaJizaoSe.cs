using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Red;

public sealed class RemiliaJizaoSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		ReactOwnerEvent(Owner.TurnEnded, OnTurnEnded);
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
