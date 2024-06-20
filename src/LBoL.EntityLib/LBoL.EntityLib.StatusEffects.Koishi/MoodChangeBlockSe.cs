using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class MoodChangeBlockSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.MoodChanged, OnPlayerMoodChanged);
	}

	private IEnumerable<BattleAction> OnPlayerMoodChanged(MoodChangeEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, Level, 0, BlockShieldType.Direct, cast: false);
		}
	}
}
