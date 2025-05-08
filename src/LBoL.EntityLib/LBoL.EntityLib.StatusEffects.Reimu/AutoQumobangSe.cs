using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class AutoQumobangSe : StatusEffect
{
	private bool _addedInStartTurnDrawing;

	protected override void OnAdded(Unit unit)
	{
		if (Level <= 0 || Count <= 0)
		{
			Debug.LogWarning(DebugName + " added incorrectly.");
			React(new RemoveStatusEffectAction(this));
		}
		if (Battle.StartTurnDrawing)
		{
			_addedInStartTurnDrawing = true;
		}
		Battle.DrawCardCount += Level;
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (_addedInStartTurnDrawing)
		{
			_addedInStartTurnDrawing = false;
			yield break;
		}
		int count = Count - 1;
		Count = count;
		NotifyActivating();
		if (Count <= 0)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}

	protected override void OnRemoved(Unit unit)
	{
		Battle.DrawCardCount -= Level;
	}
}
