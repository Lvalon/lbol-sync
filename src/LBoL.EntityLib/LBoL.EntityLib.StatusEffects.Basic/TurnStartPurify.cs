using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class TurnStartPurify : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted, (GameEventPriority)99999);
		HandleOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		if (Battle.BattleMana.HasTrivial)
		{
			yield return ConvertManaAction.Purify(Battle.BattleMana, Level);
		}
	}

	private void OnPlayerTurnEnding(UnitEventArgs args)
	{
		React(new RemoveStatusEffectAction(this));
	}
}
