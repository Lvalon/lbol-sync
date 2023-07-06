using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Starfall : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Scried, OnScried);
	}

	private IEnumerable<BattleAction> OnScried(ScryEventArgs args)
	{
		yield return DamageAction.Reaction(Owner, Level, "星落");
	}
}
