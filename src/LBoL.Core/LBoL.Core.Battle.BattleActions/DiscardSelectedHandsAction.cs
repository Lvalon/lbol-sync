using System;
using System.Collections.Generic;
using LBoL.Core.Battle.Interactions;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DiscardSelectedHandsAction : BattleAction
{
	public int Min { get; }

	public int Max { get; }

	public override bool IsModified => false;

	public override string[] Modifiers => Array.Empty<string>();

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	public DiscardSelectedHandsAction(int min, int max)
	{
		Min = min;
		Max = max;
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		SelectCardInteraction interaction = new SelectCardInteraction(Min, Max, Battle.HandZone)
		{
			Source = Source
		};
		yield return CreatePhase("Select", () =>
		{
			React(new InteractionAction(interaction));
		});
		yield return CreatePhase("Discard", () =>
		{
			React(new DiscardManyAction(interaction.SelectedCards));
		});
	}

	public override void ClearModifiers()
	{
	}

	public override string ExportDebugDetails()
	{
		return string.Empty;
	}
}
