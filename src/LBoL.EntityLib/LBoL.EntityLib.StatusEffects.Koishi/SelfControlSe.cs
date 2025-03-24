using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class SelfControlSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			if (Battle.Player.HasStatusEffect<MoodPeace>())
			{
				NotifyActivating();
				yield return new CastBlockShieldAction(Battle.Player, Count, 0, BlockShieldType.Direct, cast: false);
			}
			else if (Battle.Player.HasStatusEffect<MoodPassion>())
			{
				NotifyActivating();
				yield return BuffAction<Firepower>(Level);
			}
		}
	}
}
