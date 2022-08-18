using UnityEngine;

namespace LBoL.Core.Battle;

public abstract class EventBattleAction<TArgs> : BattleAction where TArgs : GameEventArgs
{
	public TArgs Args { get; internal set; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Args.Modifiers;

	public override bool IsCanceled => Args.IsCanceled;

	public override CancelCause CancelCause => Args.CancelCause;

	public override GameEntity CancelSource => Args.CancelSource;

	public override BattleAction SetCause(ActionCause cause)
	{
		base.SetCause(cause);
		Args.Cause = cause;
		return this;
	}

	public override BattleAction SetSource(GameEntity source)
	{
		base.SetSource(source);
		if (Args == null)
		{
			Debug.LogWarning("Args == null in " + GetType().Name);
		}
		else
		{
			Args.ActionSource = source;
		}
		return this;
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
