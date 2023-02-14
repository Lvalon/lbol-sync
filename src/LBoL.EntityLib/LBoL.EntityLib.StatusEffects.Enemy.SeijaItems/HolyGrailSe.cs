using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

public sealed class HolyGrailSe : StatusEffect
{
	private bool _done;

	protected override void OnAdded(Unit unit)
	{
		_done = false;
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		React(FirstGain(unit));
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!_done)
		{
			NotifyActivating();
			yield return new LoseAllExhibitsAction();
			_done = true;
		}
	}

	private IEnumerable<BattleAction> FirstGain(Unit unit)
	{
		yield return PerformAction.EffectMessage(unit, "SeijaExhibitLoop", "OnPropertyChanged", this);
	}
}
