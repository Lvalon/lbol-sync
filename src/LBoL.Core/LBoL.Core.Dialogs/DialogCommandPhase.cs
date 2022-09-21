namespace LBoL.Core.Dialogs;

public class DialogCommandPhase : DialogPhase
{
	public string Text { get; }

	internal DialogCommandPhase(string text)
	{
		Text = text;
	}

	public override string ToString()
	{
		return "Command: " + Text;
	}
}
