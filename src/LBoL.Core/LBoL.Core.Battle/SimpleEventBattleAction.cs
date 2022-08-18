using System.Collections.Generic;

namespace LBoL.Core.Battle;

public abstract class SimpleEventBattleAction<TArgs> : EventBattleAction<TArgs> where TArgs : GameEventArgs
{
	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("PreEvent", PreEventPhase);
		yield return CreatePhase("Main", () =>
		{
			MainPhase();
			Args.CanCancel = false;
		}, hasViewer: true);
		yield return CreatePhase("PostEvent", PostEventPhase);
	}

	protected virtual void PreEventPhase()
	{
	}

	protected virtual void MainPhase()
	{
	}

	protected virtual void PostEventPhase()
	{
	}

	internal void Trigger(GameEvent<TArgs> e)
	{
		e.Execute(Args);
	}
}
