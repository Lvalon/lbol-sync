namespace LBoL.Core.Dialogs;

public class DialogOptionsPhase : DialogPhase
{
	public DialogOption[] Options { get; }

	public DialogOptionsPhase(DialogOption[] options)
	{
		Options = options;
	}

	public override string ToString()
	{
		return $"Options: [{Options.Length}]";
	}
}
