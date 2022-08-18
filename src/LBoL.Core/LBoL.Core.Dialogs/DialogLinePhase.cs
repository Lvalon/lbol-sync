namespace LBoL.Core.Dialogs;

public class DialogLinePhase : DialogPhase
{
	public string Text { get; }

	public DialogLinePhase(string text)
	{
		Text = text;
	}

	public override string ToString()
	{
		return "Dialog: " + Text;
	}
}
