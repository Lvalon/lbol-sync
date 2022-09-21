using System.Linq;
using Yarn;

namespace LBoL.Core.Dialogs;

public class DialogLinePhase : DialogPhase
{
	private readonly string _lineId;

	private readonly object[] _args;

	internal DialogLinePhase(Line line)
	{
		_lineId = line.ID;
		_args = line.Substitutions.Cast<object>().ToArray();
	}

	public string GetLocalizedText(DialogRunner runner)
	{
		return runner.LocalizeLine(_lineId, _args);
	}
}
