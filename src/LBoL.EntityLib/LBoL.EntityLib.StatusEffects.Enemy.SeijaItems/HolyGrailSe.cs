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
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!_done)
		{
			NotifyActivating();
			yield return PerformAction.Animation(Owner, "skill1", 0.8f);
			yield return new LoseAllExhibitsAction();
			_done = true;
		}
	}
}
