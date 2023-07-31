using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Green;

public sealed class HuiyeManaSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Count = 0;
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerStarted);
	}

	private IEnumerable<BattleAction> OnOwnerStarted(UnitEventArgs args)
	{
		NotifyActivating();
		Count += Level;
		yield return new GainManaAction(ManaGroup.Philosophies(Count));
	}
}
