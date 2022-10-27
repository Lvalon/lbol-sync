using System.Collections.Generic;
using System.Linq;
using System.Text;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DieAction : BattleAction
{
	public DieEventArgs[] ArgsList { get; private set; }

	public override bool IsModified => ArgsList.Any((DieEventArgs arg) => arg.IsModified);

	public override string[] Modifiers => ArgsList.SelectMany((DieEventArgs arg) => arg.Modifiers).ToArray();

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	internal DieAction(IEnumerable<(Unit, DieCause)> dyingUnits, Unit source, GameEntity dieSource)
	{
		ArgsList = dyingUnits.Select(((Unit, DieCause) pair) =>
		{
			var (unit, dieCause) = pair;
			return new DieEventArgs
			{
				Unit = unit,
				Source = source,
				DieCause = dieCause,
				DieSource = dieSource
			};
		}).ToArray();
	}

	internal DieAction(Unit dyingUnit, DieCause dieCause, Unit source, GameEntity dieSource)
	{
		ArgsList = new DieEventArgs[1]
		{
			new DieEventArgs
			{
				Unit = dyingUnit,
				Source = source,
				DieCause = dieCause,
				DieSource = dieSource
			}
		};
	}

	public override BattleAction SetCause(ActionCause cause)
	{
		base.SetCause(cause);
		DieEventArgs[] argsList = ArgsList;
		for (int i = 0; i < argsList.Length; i++)
		{
			argsList[i].Cause = cause;
		}
		return this;
	}

	public override BattleAction SetSource(GameEntity source)
	{
		base.SetSource(source);
		DieEventArgs[] argsList = ArgsList;
		for (int i = 0; i < argsList.Length; i++)
		{
			argsList[i].ActionSource = source;
		}
		return this;
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("PreEvent", () =>
		{
			DieEventArgs[] argsList = ArgsList;
			foreach (DieEventArgs e in argsList)
			{
				e.Unit.Dying.Execute(e);
				if (e.IsCanceled)
				{
					e.Unit.Status = UnitStatus.Alive;
				}
			}
		});
		yield return CreatePhase("Main", () =>
		{
			ArgsList = ArgsList.Where((DieEventArgs arg) => !arg.IsCanceled).ToArray();
			DieEventArgs[] argsList = ArgsList;
			foreach (DieEventArgs e in argsList)
			{
				if (e.Unit is EnemyUnit enemyUnit)
				{
					(e.Power, e.BluePoint, e.Money) = Battle.GenerateEnemyPoints(enemyUnit);
					enemyUnit.EnemyPointGenerating.Execute(e);
					Battle.EnemyPointGenerating.Execute(e);
				}
				Battle.Die(e.Unit, e.Source == e.Unit, e.Power, e.BluePoint, e.Money);
				e.IsModified = true;
				e.CanCancel = false;
			}
		}, hasViewer: true);
		yield return CreatePhase("PostEvent", () =>
		{
			DieEventArgs[] argsList = ArgsList;
			foreach (DieEventArgs e in argsList)
			{
				e.Unit.Died.Execute(e);
				if (e.Unit is EnemyUnit)
				{
					Battle.EnemyDied.Execute(e);
				}
			}
		});
		yield return CreatePhase("ClearEffects", () =>
		{
			DieEventArgs[] argsList = ArgsList;
			for (int i = 0; i < argsList.Length; i++)
			{
				foreach (StatusEffect item in argsList[i].Unit.StatusEffects.ToList())
				{
					React(new RemoveStatusEffectAction(item), null, ActionCause.None);
				}
			}
		});
	}

	public override void ClearModifiers()
	{
		DieEventArgs[] argsList = ArgsList;
		for (int i = 0; i < argsList.Length; i++)
		{
			argsList[i].ClearModifiers();
		}
	}

	public override string ExportDebugDetails()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		DieEventArgs[] argsList = ArgsList;
		foreach (DieEventArgs e in argsList)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append("; ");
			}
			stringBuilder.Append(e.ExportDebugDetails());
		}
		return stringBuilder.ToString();
	}
}
