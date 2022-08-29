namespace LBoL.Core;

public class ExhibitEventArgs : GameEventArgs
{
	public Exhibit Exhibit { get; internal set; }

	protected override string GetBaseDebugString()
	{
		return "Exhibit = " + GameEventArgs.DebugString(Exhibit);
	}
}
