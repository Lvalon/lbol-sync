using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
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
		ReactOwnerEvent(Owner.TurnStarting, OnOwnerStarting);
	}

	private IEnumerable<BattleAction> OnOwnerStarting(UnitEventArgs args)
	{
		NotifyActivating();
		Count += Level;
		ManaGroup empty = ManaGroup.Empty;
		for (int i = 0; i < Count; i++)
		{
			empty += ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
		}
		yield return new GainManaAction(empty);
	}
}
