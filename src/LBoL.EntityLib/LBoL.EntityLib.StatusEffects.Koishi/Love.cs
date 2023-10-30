using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Love : StatusEffect
{
	public int Draw => 3;

	public void PayLove(int cost)
	{
		int num = Mathf.Max(0, Level - cost);
		if (num == 0)
		{
			React(new RemoveStatusEffectAction(this));
		}
		Level = num;
	}

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(unit.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (Level >= 2)
		{
			yield return new DrawManyCardAction(Draw);
			yield return new ApplyStatusEffectAction<MindPassion>(Owner);
			Level -= 2;
			if (Level == 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
