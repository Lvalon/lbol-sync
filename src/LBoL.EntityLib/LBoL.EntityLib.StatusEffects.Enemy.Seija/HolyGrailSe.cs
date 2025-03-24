using System;
using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class HolyGrailSe : SeijaSe
{
	private bool _happened;

	protected override Type ExhibitType => typeof(HolyGrail);

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		_happened = false;
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && !_happened && Owner.IsAlive)
		{
			NotifyActivating();
			yield return PerformAction.Animation(Owner, "skill1", 0.8f);
			yield return new LoseAllExhibitsAction();
			_happened = true;
		}
	}
}
