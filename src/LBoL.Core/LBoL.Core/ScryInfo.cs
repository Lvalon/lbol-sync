namespace LBoL.Core;

public struct ScryInfo
{
	public int Count { get; set; }

	public ScryInfo(int count)
	{
		Count = count;
	}

	public ScryInfo IncreasedBy(int delta)
	{
		return new ScryInfo(Count + delta);
	}
}
