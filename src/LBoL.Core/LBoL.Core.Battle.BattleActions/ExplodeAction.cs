using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core.Battle.BattleActions;

public sealed class ExplodeAction : BattleAction
{
	private bool _dealingPassed;

	public DieEventArgs DieArgs { get; }

	public DamageDealingEventArgs DealingArgs { get; }

	public DamageEventArgs[] DamageArgs { get; }

	public string GunName { get; }

	public GunType GunType { get; }

	public override bool IsModified
	{
		get
		{
			if (!_dealingPassed)
			{
				return DealingArgs.IsModified;
			}
			if (!DieArgs.IsModified)
			{
				return DamageArgs.Any((DamageEventArgs a) => a.IsModified);
			}
			return true;
		}
	}

	public override string[] Modifiers
	{
		get
		{
			if (!_dealingPassed)
			{
				return DealingArgs.Modifiers;
			}
			return DieArgs.Modifiers.Concat(DamageArgs.SelectMany((DamageEventArgs arg) => arg.Modifiers)).Distinct().ToArray();
		}
	}

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	public ExplodeAction(EnemyUnit unit, IEnumerable<Unit> damageTargets, DamageInfo damageInfo, DieCause dieCause, GameEntity dieSource, string gunName = "Instant", GunType gunType = GunType.Single)
	{
		Unit[] array = damageTargets.ToArray();
		DealingArgs = new DamageDealingEventArgs
		{
			Source = unit,
			Targets = array,
			GunName = gunName,
			DamageInfo = damageInfo
		};
		DamageArgs = array.Select((Unit t) => new DamageEventArgs
		{
			Source = unit,
			Target = t,
			GunName = gunName
		}).ToArray();
		DieArgs = new DieEventArgs
		{
			Unit = unit,
			Source = unit,
			DieCause = dieCause,
			DieSource = dieSource,
			CanCancel = false
		};
		GunName = gunName;
		GunType = gunType;
	}

	public ExplodeAction(EnemyUnit unit, Unit damageTarget, DamageInfo damageInfo, DieCause dieCause, GameEntity dieSource, string gunName = "Instant", GunType gunType = GunType.Single)
		: this(unit, new Unit[1] { damageTarget }, damageInfo, dieCause, dieSource, gunName, gunType)
	{
	}

	public override BattleAction SetCause(ActionCause cause)
	{
		base.SetCause(cause);
		DieArgs.Cause = cause;
		DealingArgs.Cause = cause;
		DamageEventArgs[] damageArgs = DamageArgs;
		for (int i = 0; i < damageArgs.Length; i++)
		{
			damageArgs[i].Cause = cause;
		}
		return this;
	}

	public override BattleAction SetSource(GameEntity source)
	{
		base.SetSource(source);
		DieArgs.ActionSource = source;
		DealingArgs.ActionSource = source;
		DamageEventArgs[] damageArgs = DamageArgs;
		for (int i = 0; i < damageArgs.Length; i++)
		{
			damageArgs[i].ActionSource = source;
		}
		return this;
	}

	public override void ClearModifiers()
	{
		DieArgs.ClearModifiers();
		DamageEventArgs[] damageArgs = DamageArgs;
		for (int i = 0; i < damageArgs.Length; i++)
		{
			damageArgs[i].ClearModifiers();
		}
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		if (DealingArgs.Targets.All((Unit t) => t.IsDead))
		{
			Debug.LogWarning("[ExplodeAction] Targets [" + string.Join(", ", DealingArgs.Targets.Select((Unit t) => t.Name)) + "] all dead, action is canceled");
			yield break;
		}
		Unit source = DealingArgs.Source;
		if (source != null)
		{
			yield return CreateEventPhase("DamageDealing", DealingArgs, source.DamageDealing);
		}
		_dealingPassed = true;
		DamageInfo damageInfo = DealingArgs.DamageInfo;
		foreach (var item4 in DealingArgs.Targets.Zip(DamageArgs))
		{
			Unit item = item4.Item1;
			DamageEventArgs item2 = item4.Item2;
			item2.DamageInfo = damageInfo;
			if (item2.Target.IsInvalidTarget)
			{
				item2.ForceCancelBecause(CancelCause.InvalidTarget);
			}
			else
			{
				yield return CreateEventPhase("DamageReceiving", item2, item.DamageReceiving);
			}
		}
		yield return CreatePhase("MeasureDamage", () =>
		{
			DamageEventArgs[] damageArgs3 = DamageArgs;
			foreach (DamageEventArgs e6 in damageArgs3)
			{
				if (e6.IsCanceled)
				{
					break;
				}
				e6.DamageInfo = e6.Target.MeasureDamage(e6.DamageInfo);
				e6.IsModified = true;
			}
		});
		DamageEventArgs[] damageArgs = DamageArgs;
		foreach (DamageEventArgs e in damageArgs)
		{
			Unit source2 = e.Source;
			if (source2 != null && !e.IsCanceled)
			{
				yield return CreateEventPhase("DamageGiving", e, source2.DamageGiving);
			}
		}
		damageArgs = DamageArgs;
		foreach (DamageEventArgs e2 in damageArgs)
		{
			if (!e2.IsCanceled)
			{
				yield return CreateEventPhase("DamageTaking", e2, e2.Target.DamageTaking);
			}
		}
		yield return CreatePhase("Die", () =>
		{
			DieArgs.Unit.Status = UnitStatus.Dying;
			EnemyUnit enemyUnit = (EnemyUnit)DieArgs.Unit;
			(DieArgs.Power, DieArgs.BluePoint, DieArgs.Money) = Battle.GenerateEnemyPoints(enemyUnit);
			enemyUnit.EnemyPointGenerating.Execute(DieArgs);
			Battle.EnemyPointGenerating.Execute(DieArgs);
			Battle.Die(DieArgs.Unit, DieArgs.Source == DieArgs.Unit, DieArgs.Power, DieArgs.BluePoint, DieArgs.Money);
			DieArgs.IsModified = true;
			DieArgs.Unit.Died.Execute(DieArgs);
			Battle.EnemyDied.Execute(DieArgs);
		});
		yield return CreatePhase("Main", () =>
		{
			DamageEventArgs[] damageArgs3 = DamageArgs;
			foreach (DamageEventArgs e6 in damageArgs3)
			{
				if (e6.IsCanceled)
				{
					break;
				}
				e6.DamageInfo = Battle.Damage(e6.Source, e6.Target, e6.DamageInfo, Source);
				e6.IsModified = true;
			}
		}, hasViewer: true);
		List<(Unit, DieCause)> deadUnits = new List<(Unit, DieCause)>();
		DamageEventArgs[] damageArgs2 = DamageArgs;
		foreach (DamageEventArgs e3 in damageArgs2)
		{
			Unit target = e3.Target;
			if (target.Hp == 0 && target.Status == UnitStatus.Alive)
			{
				target.Status = UnitStatus.Dying;
				DieCause item3 = e3.DamageInfo.DamageType switch
				{
					DamageType.HpLose => DieCause.LoseHp, 
					DamageType.Reaction => DieCause.Reaction, 
					DamageType.Attack => DieCause.Attack, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				deadUnits.Add((target, item3));
			}
		}
		if (deadUnits.Count > 0)
		{
			yield return CreatePhase("Dying", () =>
			{
				React(new DieAction(deadUnits, DealingArgs.Source, DealingArgs.ActionSource), Source);
			});
		}
		damageArgs = DamageArgs;
		foreach (DamageEventArgs e4 in damageArgs)
		{
			if (!e4.IsCanceled)
			{
				Unit source3 = e4.Source;
				if (source3 != null)
				{
					yield return CreateEventPhase("DamageDealt", e4, source3.DamageDealt);
				}
			}
		}
		damageArgs = DamageArgs;
		foreach (DamageEventArgs e5 in damageArgs)
		{
			if (!e5.IsCanceled)
			{
				yield return CreateEventPhase("DamageReceived", e5, e5.Target.DamageReceived);
			}
		}
		yield return CreatePhase("ClearEffects", () =>
		{
			foreach (StatusEffect item5 in DieArgs.Unit.StatusEffects.ToList())
			{
				Battle.React(new RemoveStatusEffectAction(item5), null, ActionCause.None);
			}
		});
	}

	public override string ExportDebugDetails()
	{
		if (!_dealingPassed)
		{
			return "Damage: " + DealingArgs.ExportDebugDetails() + "; Die: " + DieArgs.ExportDebugDetails();
		}
		return "Damage: [" + string.Join(", ", DamageArgs.Select((DamageEventArgs a) => a.ExportDebugDetails())) + "]; Die: " + DieArgs.ExportDebugDetails();
	}
}
