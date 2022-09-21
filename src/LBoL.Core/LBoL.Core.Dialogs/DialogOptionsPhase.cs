using System.Collections.Generic;
using System.Linq;

namespace LBoL.Core.Dialogs;

public sealed class DialogOptionsPhase : DialogPhase
{
	public DialogOption[] Options { get; }

	internal DialogOptionsPhase(IEnumerable<DialogOption> options)
	{
		Options = options.ToArray();
	}

	public override string ToString()
	{
		return $"Options: [{Options.Length}]";
	}
}
