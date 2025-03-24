using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core.Battle.BattleActions;

public sealed class RemoveDollAction : EventBattleAction<DollEventArgs>
{
	public RemoveDollAction(Doll doll)
	{
		Args = new DollEventArgs
		{
			Doll = doll
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("DollRemoving", Args, Battle.DollRemoving);
		Doll doll = Args.Doll;
		IEnumerable<BattleAction> reactor = doll.OnRemove();
		if (reactor != null)
		{
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialRemove", () =>
			{
				React(new Reactor(StatisticalTotalDamageAction.WrapReactorWithStats(reactor, damageActions)), doll, ActionCause.Doll);
			});
			if (damageActions.NotEmpty())
			{
				yield return CreatePhase("Statistics", () =>
				{
					Battle.React(new StatisticalTotalDamageAction(damageActions), doll, ActionCause.Doll);
				});
			}
		}
		yield return CreatePhase("Main", () =>
		{
			PlayerUnit player = Battle.Player;
			if (player.HasDoll(doll))
			{
				player.RemoveDoll(doll);
			}
			else
			{
				Debug.LogError("[Battle] Removing doll " + Args.Doll.DebugName + " failed");
			}
		}, hasViewer: true);
		yield return CreateEventPhase("DollRemoved", Args, Battle.DollRemoved);
	}
}
