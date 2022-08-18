using System.Collections.Generic;

namespace LBoL.Core.Battle.BattleActions;

public sealed class StartBattleAction : SimpleAction
{
	private readonly GameEventArgs _args;

	internal StartBattleAction()
	{
		_args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("BattleStarting", _args, Battle.BattleStarting);
		yield return CreatePhase("Main", Battle.StartBattle, hasViewer: true);
		yield return CreateEventPhase("BattleStarted", _args, Battle.BattleStarted);
	}
}
