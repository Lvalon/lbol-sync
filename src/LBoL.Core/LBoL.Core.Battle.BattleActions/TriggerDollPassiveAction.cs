using System.Collections.Generic;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core.Battle.BattleActions;

public sealed class TriggerDollPassiveAction : EventBattleAction<DollTriggeredEventArgs>
{
	public TriggerDollPassiveAction(Doll doll, bool remove = false)
	{
		Args = new DollTriggeredEventArgs
		{
			Doll = doll,
			Remove = remove
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		List<DamageAction> damageActions = new List<DamageAction>();
		yield return CreatePhase("DollAction", () =>
		{
			Doll doll = Args.Doll;
			Battle.React(new Reactor(doll.GetPassiveActions(damageActions)), doll, ActionCause.Doll);
		});
		yield return CreatePhase("AfterTrigger", () =>
		{
			if (Args.Remove)
			{
				Doll doll = Args.Doll;
				PlayerUnit player = Battle.Player;
				if (player.HasDoll(doll))
				{
					player.RemoveDoll(doll);
				}
				else
				{
					Debug.LogError("[Battle] Removing doll " + Args.Doll.DebugName + " failed");
				}
			}
		}, hasViewer: true);
		if (damageActions.Count > 0)
		{
			yield return CreatePhase("Statistics", () =>
			{
				Battle.React(new StatisticalTotalDamageAction(damageActions), Args.Doll, ActionCause.Doll);
			});
		}
		yield return CreateEventPhase("DollTriggeredPassive", Args, Battle.DollTriggeredPassive);
	}
}
