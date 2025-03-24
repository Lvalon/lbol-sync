using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn.Partners;

[UsedImplicitly]
public sealed class LunaClockSe : ExtraTurnPartner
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
		HandleOwnerEvent(Owner.DamageDealing, OnDamageDealing);
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
		Highlight = true;
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (ThisTurnActivating && args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(0);
			args.AddModifier(this);
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				NotifyActivating();
			}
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
