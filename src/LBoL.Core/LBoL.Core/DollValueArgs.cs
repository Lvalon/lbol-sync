namespace LBoL.Core;

public class DollValueArgs : GameEventArgs
{
	public int Value { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"Value = {Value}";
	}
}
