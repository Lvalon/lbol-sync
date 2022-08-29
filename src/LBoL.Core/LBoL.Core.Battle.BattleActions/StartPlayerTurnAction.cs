using System.Collections.Generic;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class StartPlayerTurnAction : SimpleAction
{
	public UnitEventArgs Args { get; }

	public Unit Unit { get; }

	public bool IsExtra { get; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Args.Modifiers;

	public override bool IsCanceled => false;

	internal StartPlayerTurnAction(Unit unit, bool isExtra)
	{
		Unit = unit;
		IsExtra = isExtra;
		Args = new UnitEventArgs
		{
			Unit = unit,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Viewer", () =>
		{
		}, hasViewer: true);
		yield return CreatePhase("LoseBlock", () =>
		{
			TurnStartDontLoseBlock statusEffect = Unit.GetStatusEffect<TurnStartDontLoseBlock>();
			if (statusEffect != null)
			{
				int level = statusEffect.Level - 1;
				statusEffect.Level = level;
				if (statusEffect.Level == 0)
				{
					React(new RemoveStatusEffectAction(statusEffect));
				}
			}
			else
			{
				React(new LoseBlockShieldAction(Unit, Unit.Block, 0), null, ActionCause.TurnStart);
			}
		});
		yield return CreateEventPhase("TurnStarting", Args, Battle.Player.TurnStarting);
		yield return CreatePhase("DecreaseDuration", () =>
		{
			Battle.TurnStartDecreaseDuration(Battle.Player);
		});
		yield return CreatePhase("Main", () =>
		{
			Battle.StartPlayerTurn();
		});
		yield return CreateEventPhase("TurnStarted", Args, Battle.Player.TurnStarted);
		yield return CreatePhase("InTurn", () =>
		{
			Battle.Player.IsInTurn = true;
		});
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
