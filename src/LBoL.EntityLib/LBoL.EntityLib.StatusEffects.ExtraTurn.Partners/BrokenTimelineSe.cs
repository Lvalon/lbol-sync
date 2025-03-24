using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn.Partners;

[UsedImplicitly]
public sealed class BrokenTimelineSe : ExtraTurnPartner
{
	private bool _presentationOnce;

	protected override void OnAdded(Unit unit)
	{
		_presentationOnce = true;
		ThisTurnActivating = false;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			if (Battle.Player.IsExtraTurn && !Battle.Player.IsSuperExtraTurn && Battle.Player.GetStatusEffectExtend<ExtraTurnPartner>() == this)
			{
				ThisTurnActivating = true;
			}
		});
		HandleOwnerEvent(Battle.ManaGaining, OnManaGaining);
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
	}

	private void OnManaGaining(ManaEventArgs args)
	{
		if (ThisTurnActivating && args.Cause == ActionCause.TurnStart)
		{
			if (_presentationOnce)
			{
				NotifyActivating();
				_presentationOnce = false;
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
		if (ThisTurnActivating)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
