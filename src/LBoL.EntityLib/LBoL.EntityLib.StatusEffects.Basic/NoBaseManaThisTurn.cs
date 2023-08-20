using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class NoBaseManaThisTurn : StatusEffect
{
	private bool presentation;

	protected override void OnAdded(Unit unit)
	{
		presentation = true;
		HandleOwnerEvent(Battle.ManaGaining, OnManaGaining);
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
	}

	private void OnManaGaining(ManaEventArgs args)
	{
		if (args.Cause == ActionCause.TurnStart)
		{
			if (presentation)
			{
				NotifyActivating();
				presentation = false;
			}
			if (Battle.ExtraTurnMana.IsEmpty)
			{
				args.CancelBy(this);
				return;
			}
			args.Value = Battle.ExtraTurnMana;
			args.AddModifier(this);
		}
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
