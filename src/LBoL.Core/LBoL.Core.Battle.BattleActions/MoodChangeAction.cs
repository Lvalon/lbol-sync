using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class MoodChangeAction : EventBattleAction<MoodChangeEventArgs>
{
	private sealed class MoodChangeAchievementCounter : ICustomCounter
	{
		private int _counter;

		public CustomCounterResetTiming AutoResetTiming => CustomCounterResetTiming.PlayerTurnStart;

		public void Increase(BattleController battle)
		{
			_counter++;
			if (_counter >= 7 && battle.GameRun.IsAutoSeed && battle.GameRun.JadeBoxes.Empty())
			{
				battle.GameRun.AchievementHandler.UnlockAchievement(AchievementKey.MoodChange);
			}
		}

		public void Reset(BattleController battle)
		{
			_counter = 0;
		}
	}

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

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("MoodChanging", Args, Args.Unit.MoodChanging);
		if (Args.BeforeMood != null)
		{
			yield return CreatePhase("LeaveMood", () =>
			{
				React(new RemoveStatusEffectAction(Args.BeforeMood));
			});
		}
		Battle.IncreaseCounter<MoodChangeAchievementCounter>();
		yield return CreateEventPhase("MoodChanged", Args, Args.Unit.MoodChanged);
	}
}
