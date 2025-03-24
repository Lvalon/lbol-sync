using System.Collections.Generic;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class StartEnemyTurnAction : SimpleAction
{
	private readonly UnitEventArgs _args;

	public EnemyUnit Unit { get; }

	internal StartEnemyTurnAction(EnemyUnit enemy)
	{
		Unit = enemy;
		_args = new UnitEventArgs
		{
			Unit = enemy,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Viewer", () =>
		{
		}, hasViewer: true);
		yield return CreatePhase("LoseBlockGraze", () =>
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
			if (!Unit.HasStatusEffect<WindGirl>())
			{
				Unit.GetStatusEffect<Graze>()?.LoseGraze();
			}
		});
		yield return CreateEventPhase("TurnStarting", _args, Unit.TurnStarting);
		yield return CreatePhase("DecreaseDuration", () =>
		{
			Battle.TurnStartDecreaseDuration(Unit);
		});
		yield return CreatePhase("Main", () =>
		{
			Battle.StartEnemyTurn(Unit);
		});
		yield return CreateEventPhase("TurnStarted", _args, Unit.TurnStarted);
		yield return CreatePhase("IsInTurn", () =>
		{
			Unit.IsInTurn = true;
		});
	}
}
