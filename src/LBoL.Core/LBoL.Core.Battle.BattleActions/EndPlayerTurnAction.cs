using System;
using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class EndPlayerTurnAction : BattleAction
{
	public UnitEventArgs Args { get; }

	public Unit Unit { get; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Array.Empty<string>();

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	internal EndPlayerTurnAction(Unit unit)
	{
		Unit = unit;
		Args = new UnitEventArgs
		{
			Unit = unit,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("OutTurn", () =>
		{
			Battle.Player.IsInTurn = false;
		});
		yield return CreateEventPhase("TurnEnding", Args, Battle.Player.TurnEnding);
		yield return CreatePhase("Main", Battle.EndPlayerTurn, hasViewer: true);
		yield return CreatePhase("DecreaseDuration", () =>
		{
			Battle.TurnEndDecreaseDuration(Unit);
		});
		yield return CreateEventPhase("TurnEnded", Args, Battle.Player.TurnEnded);
	}

	public override void ClearModifiers()
	{
		Args.ClearModifiers();
	}

	public override string ExportDebugDetails()
	{
		return Args.ExportDebugDetails();
	}
}
