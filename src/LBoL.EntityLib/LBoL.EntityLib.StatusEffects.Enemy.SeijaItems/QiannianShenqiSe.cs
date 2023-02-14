using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

public sealed class QiannianShenqiSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
		});
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		React(FirstGain(unit));
	}

	private void OnPredraw(CardEventArgs args)
	{
		if (Count > 0)
		{
			int count = Count - 1;
			Count = count;
		}
		else
		{
			NotifyActivating();
			args.CancelBy(this);
		}
	}

	private IEnumerable<BattleAction> FirstGain(Unit unit)
	{
		yield return PerformAction.EffectMessage(unit, "SeijaExhibitLoop", "OnPropertyChanged", this);
	}
}
