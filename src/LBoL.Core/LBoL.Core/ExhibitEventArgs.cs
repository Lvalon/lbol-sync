namespace LBoL.Core;

public class ExhibitEventArgs : GameEventArgs
{
	public Exhibit Exhibit { get; set; }

	protected override string GetBaseDebugString()
	{
		return "Exhibit = " + GameEventArgs.DebugString(Exhibit);
	}
}
