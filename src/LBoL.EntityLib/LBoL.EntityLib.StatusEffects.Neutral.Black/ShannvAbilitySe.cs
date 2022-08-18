using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.StatusEffects.Neutral.Black;

public sealed class ShannvAbilitySe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (EnemyUnit alife in Battle.EnemyGroup.Alives)
		{
			if (alife.IsAlive)
			{
				yield return new ApplyStatusEffectAction<Poison>(alife, Level, null, null, null, 0.2f);
			}
		}
	}
}
