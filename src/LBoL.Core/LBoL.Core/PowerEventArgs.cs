namespace LBoL.Core;

public class PowerEventArgs : GameEventArgs
{
	public int Power { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"Power = {Power}";
	}
}
