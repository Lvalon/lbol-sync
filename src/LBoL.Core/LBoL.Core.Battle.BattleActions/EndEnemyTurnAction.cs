using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class EndEnemyTurnAction : BattleAction
{
	public UnitEventArgs Args { get; }

	public EnemyUnit Unit { get; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Args.Modifiers;

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	internal EndEnemyTurnAction(EnemyUnit enemy)
	{
		Unit = enemy;
		Args = new UnitEventArgs
		{
			Unit = enemy,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("OutTurn", () =>
		{
			Unit.IsInTurn = false;
		});
		yield return CreateEventPhase("TurnEnding", Args, Args.Unit.TurnEnding);
		yield return CreatePhase("Main", () =>
		{
			Battle.EndEnemyTurn(Unit);
		}, hasViewer: true);
		yield return CreatePhase("DecreaseDuration", () =>
		{
			Battle.TurnEndDecreaseDuration(Unit);
		});
		yield return CreateEventPhase("TurnEnded", Args, Args.Unit.TurnEnded);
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
