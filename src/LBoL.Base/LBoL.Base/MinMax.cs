using Untitled.ConfigDataBuilder.Base;

namespace LBoL.Base;

[ConfigValueConverter(typeof(MinMaxConverter), new string[] { "min-max" })]
public struct MinMax
{
	public int Min { get; }

	public int Max { get; }

	public MinMax(int min = 0, int max = 0)
	{
		Min = min;
		Max = max;
	}
}
