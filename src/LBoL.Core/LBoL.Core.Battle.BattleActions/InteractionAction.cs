using System;
using System.Collections.Generic;

namespace LBoL.Core.Battle.BattleActions;

public sealed class InteractionAction : BattleAction
{
	private readonly Interaction _interaction;

	public override bool IsModified => false;

	public override string[] Modifiers => Array.Empty<string>();

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	public override string Name => base.Name + " (" + _interaction.GetType().Name + ")";

	public InteractionAction(Interaction interaction, bool canCancel = false)
	{
		_interaction = interaction;
		_interaction.CanCancel = canCancel;
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Resolve", Battle.GameRun.InteractionViewer.View(_interaction));
	}

	public override void ClearModifiers()
	{
	}

	public override string ExportDebugDetails()
	{
		return string.Empty;
	}
}
