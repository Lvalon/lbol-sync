using System.Linq;

namespace LBoL.Core;

public class ExhibitsEventArgs : GameEventArgs
{
	public Exhibit[] Exhibits { get; internal set; }

	protected override string GetBaseDebugString()
	{
		if (Exhibits == null)
		{
			return "";
		}
		return "Exhibit = " + string.Join(", ", Exhibits.Select(GameEventArgs.DebugString));
	}
}
