using Yarn;

namespace LBoL.Core.Dialogs;

public class DialogLinePhase : DialogPhase
{
	private readonly string _lineId;

	private readonly string[] _args;

	public LineAlignment Alignment { get; set; }

	public bool LargeFont { get; set; }

	internal DialogLinePhase(Line line)
	{
		_lineId = line.ID;
		_args = line.Substitutions;
	}

	public string GetLocalizedText(DialogRunner runner)
	{
		string text = runner.LocalizeLine(_lineId, _args);
		if (LargeFont)
		{
			text = "<size=130%>" + text + "</size>";
		}
		return text;
	}
}
