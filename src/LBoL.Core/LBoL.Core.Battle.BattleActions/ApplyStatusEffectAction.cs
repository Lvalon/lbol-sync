using System;
using LBoL.Base.Extensions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class ApplyStatusEffectAction : SimpleEventBattleAction<StatusEffectApplyEventArgs>
{
	public ApplyStatusEffectAction(Type type, Unit target, int? level = null, int? duration = null, int? count = null, int? limit = null, float occupationTime = 0f, bool startAutoDecreasing = true)
	{
		if (!typeof(StatusEffect).IsAssignableFrom(type))
		{
			throw new ArgumentException("<" + type.Name + "> is not StatusEffect");
		}
		StatusEffect statusEffect = Library.CreateStatusEffect(type);
		statusEffect.IsAutoDecreasing = startAutoDecreasing;
		Args = new StatusEffectApplyEventArgs
		{
			Unit = target,
			Effect = statusEffect,
			OccupationTime = occupationTime
		};
		if (statusEffect.HasLevel)
		{
			if (!level.HasValue)
			{
				throw new ArgumentException(type.Name + "'s Level is not provided.");
			}
			int num = Math.Min(level.Value, 9999);
			statusEffect.SetInitLevel(num);
			Args.Level = num;
		}
		if (statusEffect.HasDuration)
		{
			if (!duration.HasValue)
			{
				throw new ArgumentException(type.Name + "'s Duration is not provided.");
			}
			int num2 = Math.Min(duration.Value, 9999);
			statusEffect.SetInitDuration(num2);
			Args.Duration = num2;
		}
		if (statusEffect.HasCount && count.HasValue)
		{
			int num3 = Math.Min(count.Value, 9999);
			statusEffect.SetInitCount(num3);
			Args.Count = num3;
		}
		if (limit.HasValue)
		{
			statusEffect.Limit = limit.Value;
		}
	}

	protected override void PreEventPhase()
	{
		Trigger(Args.Unit.StatusEffectAdding);
	}

	protected override void MainPhase()
	{
		if (Args.Unit.IsInvalidTarget)
		{
			Args.ForceCancelBecause(CancelCause.InvalidTarget);
			return;
		}
		StatusEffectAddResult? addResult = Battle.TryAddStatusEffect(Args.Unit, Args.Effect);
		if (!addResult.HasValue)
		{
			Args.ForceCancelBecause(CancelCause.Failure);
		}
		else
		{
			Args.AddResult = addResult;
		}
		Args.IsModified = true;
		Args.CanCancel = false;
	}

	protected override void PostEventPhase()
	{
		Trigger(Args.Unit.StatusEffectAdded);
	}
}
[ActionViewerType(typeof(ApplyStatusEffectAction))]
public sealed class ApplyStatusEffectAction<TEffect> : ApplyStatusEffectAction where TEffect : StatusEffect
{
	public override string Name => "ApplyStatusEffectAction".TryRemoveEnd("Action");

	public ApplyStatusEffectAction(Unit target, int? level = null, int? duration = null, int? count = null, int? limit = null, float occupationTime = 0f, bool startAutoDecreasing = true)
		: base(typeof(TEffect), target, level, duration, count, limit, occupationTime, startAutoDecreasing)
	{
	}
}
