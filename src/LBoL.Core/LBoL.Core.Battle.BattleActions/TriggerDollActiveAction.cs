using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class TriggerDollActiveAction : EventBattleAction<DollTriggeredEventArgs>
{
	public TriggerDollActiveAction(Doll doll, bool remove = true)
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
			Battle.React(new Reactor(doll.GetActiveActions(damageActions)), doll, ActionCause.Doll);
		});
		yield return CreatePhase("AfterTrigger", () =>
		{
			if (Args.Remove)
			{
				Battle.React(new RemoveDollAction(Args.Doll), Args.Doll, ActionCause.Doll);
			}
		}, hasViewer: true);
		if (damageActions.Count > 0)
		{
			yield return CreatePhase("Statistics", () =>
			{
				Battle.React(new StatisticalTotalDamageAction(damageActions), Args.Doll, ActionCause.Doll);
			});
		}
		yield return CreateEventPhase("DollTriggeredActive", Args, Battle.DollTriggeredActive);
	}
}
