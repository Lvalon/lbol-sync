using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class MoodChangeAction : SimpleEventBattleAction<MoodChangeEventArgs>
{
	public MoodChangeAction(Unit unit, Mood before, Mood after)
	{
		Args = new MoodChangeEventArgs
		{
			Unit = unit,
			BeforeMood = before,
			AfterMood = after
		};
		if (Args.Unit == null)
		{
			Args.ForceCancelBecause(CancelCause.InvalidTarget);
		}
	}

	protected override void PreEventPhase()
	{
		Trigger(Args.Unit.MoodChanging);
	}

	protected override void PostEventPhase()
	{
		Trigger(Args.Unit.MoodChanged);
	}
}
