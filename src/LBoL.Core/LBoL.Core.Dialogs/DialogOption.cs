using Yarn;

namespace LBoL.Core.Dialogs;

public class DialogOption
{
	private readonly string _lineId;

	private readonly string[] _args;

	public int Id { get; }

	public bool Available { get; }

	public DialogOptionData Data { get; set; }

	internal DialogOption(Line line, int id, bool available)
	{
		_lineId = line.ID;
		_args = line.Substitutions;
		Id = id;
		Available = available;
	}

	public string GetLocalizedText(DialogRunner runner)
	{
		return runner.LocalizeLine(_lineId, _args);
	}
}
