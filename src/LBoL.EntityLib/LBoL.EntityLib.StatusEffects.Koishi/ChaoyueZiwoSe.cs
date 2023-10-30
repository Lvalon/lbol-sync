using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class ChaoyueZiwoSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Owner.HasStatusEffect<MindPeace>())
		{
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Level);
			yield return new ApplyStatusEffectAction<Spirit>(Owner, Level);
		}
	}
}
