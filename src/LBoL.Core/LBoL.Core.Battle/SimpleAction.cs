using System;
using System.Collections.Generic;

namespace LBoL.Core.Battle;

public abstract class SimpleAction : BattleAction
{
	public override bool IsModified => false;

	public override string[] Modifiers => Array.Empty<string>();

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Resolve", ResolvePhase, hasViewer: true);
	}

	protected virtual void ResolvePhase()
	{
	}

	public override void ClearModifiers()
	{
	}

	public override string ExportDebugDetails()
	{
		return null;
	}
}
