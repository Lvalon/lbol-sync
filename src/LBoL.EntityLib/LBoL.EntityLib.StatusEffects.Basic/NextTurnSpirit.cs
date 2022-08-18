using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class NextTurnSpirit : StatusEffect, IOpposing<NextTurnSpiritNegative>
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		yield return new ApplyStatusEffectAction<TempSpirit>(Owner, Level, 2);
		yield return new RemoveStatusEffectAction(this);
	}

	public OpposeResult Oppose(NextTurnSpiritNegative other)
	{
		if (Level < other.Level)
		{
			other.Level -= Level;
			return OpposeResult.KeepOther;
		}
		if (Level == other.Level)
		{
			return OpposeResult.Neutralize;
		}
		Level -= other.Level;
		NotifyChanged();
		return OpposeResult.KeepSelf;
	}
}
