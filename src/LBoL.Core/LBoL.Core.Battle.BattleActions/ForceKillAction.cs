using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class ForceKillAction : SimpleEventBattleAction<ForceKillEventArgs>
{
	public ForceKillAction(Unit source, Unit target)
	{
		Args = new ForceKillEventArgs
		{
			Source = source,
			Target = target
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Main", () =>
		{
			Battle.ForceKill(Args.Source, Args.Target);
		}, hasViewer: true);
		yield return CreatePhase("Dying", () =>
		{
			React(new DieAction(Args.Target, DieCause.ForceKill, Args.Source, Args.ActionSource), Source);
		});
	}
}
