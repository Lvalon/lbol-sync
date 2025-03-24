using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class CloseEyeSe : StatusEffect
{
	private bool Hidden { get; set; }

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.RoundStarting, OnRoundStarting);
		ReactOwnerEvent(Battle.AllEnemyTurnStarting, OnEnemyTurnStarting);
	}

	private void OnRoundStarting(GameEventArgs args)
	{
		int level = Level - 1;
		Level = level;
		if (!Hidden)
		{
			Hidden = true;
			BattleController battle = Battle;
			level = battle.HideEnemyIntentionLevel + 1;
			battle.HideEnemyIntentionLevel = level;
		}
	}

	private IEnumerable<BattleAction> OnEnemyTurnStarting(GameEventArgs args)
	{
		if (Level <= 0)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}

	protected override void OnRemoving(Unit unit)
	{
		if (Hidden)
		{
			Hidden = false;
			BattleController battle = Battle;
			int hideEnemyIntentionLevel = battle.HideEnemyIntentionLevel - 1;
			battle.HideEnemyIntentionLevel = hideEnemyIntentionLevel;
			if (!Battle.HideEnemyIntention)
			{
				Battle.RevealHiddenIntentions();
			}
		}
	}
}
