namespace LBoL.Core;

public class ScryEventArgs : GameEventArgs
{
	public ScryInfo ScryInfo { get; set; }

	protected override string GetBaseDebugString()
	{
		return ScryInfo.Count.ToString();
	}
}
