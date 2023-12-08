using LBoL.Core.StatusEffects;

namespace LBoL.Core.Battle.BattleActions;

public sealed class RemoveStatusEffectAction : SimpleEventBattleAction<StatusEffectEventArgs>
{
	public RemoveStatusEffectAction(StatusEffect effect, bool forced = true, float occupationTime = 0.1f)
	{
		Args = new StatusEffectEventArgs
		{
			Effect = effect,
			Unit = effect.Owner,
			CanCancel = !forced,
			OccupationTime = occupationTime
		};
		if (Args.Unit == null)
		{
			Args.ForceCancelBecause(CancelCause.InvalidTarget);
		}
	}

	protected override void PreEventPhase()
	{
		Trigger(Args.Unit.StatusEffectRemoving);
	}

	protected override void MainPhase()
	{
		if (!Battle.RemoveStatusEffect(Args.Unit, Args.Effect))
		{
			Args.ForceCancelBecause(CancelCause.Failure);
		}
		Args.CanCancel = false;
	}

	protected override void PostEventPhase()
	{
		Trigger(Args.Unit.StatusEffectRemoved);
	}
}
