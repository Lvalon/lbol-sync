namespace LBoL.Core.Dialogs;

public class DialogOption
{
	public int Id { get; }

	public string Text { get; }

	public bool Available { get; }

	public DialogOptionData Data { get; set; }

	public DialogOption(int id, string text, bool available)
	{
		Id = id;
		Text = text;
		Available = available;
	}
}
