using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Green;

public sealed class RangziFanshuSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.BattleEnding, OnBattleEnding);
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs args)
	{
		if (Battle.Player.IsAlive)
		{
			NotifyActivating();
			yield return new HealAction(Battle.Player, Battle.Player, Level);
		}
	}
}
