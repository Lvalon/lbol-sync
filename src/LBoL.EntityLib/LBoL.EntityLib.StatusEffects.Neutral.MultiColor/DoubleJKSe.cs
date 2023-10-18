using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

namespace LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

public sealed class DoubleJKSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.Player.IsExtraTurn)
		{
			yield return new ApplyStatusEffectAction<ExtraTurn>(Battle.Player, 1);
			yield return new ApplyStatusEffectAction<TurnStartDontLoseBlock>(Battle.Player, 1);
			PlayerUnit player = Battle.Player;
			int? limit = Level;
			yield return new ApplyStatusEffectAction<HuiyeTimeSe>(player, null, null, null, limit);
		}
	}
}
