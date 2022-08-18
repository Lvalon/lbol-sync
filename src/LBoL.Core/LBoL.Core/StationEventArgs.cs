using LBoL.Core.Stations;

namespace LBoL.Core;

public class StationEventArgs : GameEventArgs
{
	public Station Station { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"Station = {Station}";
	}
}
