using System.IO;
using Untitled.ConfigDataBuilder.Base;

namespace LBoL.Base;

public sealed class MinMaxConverter : IMultiSegConfigValueConverter<MinMax>
{
	public MinMax Parse(string[] segs)
	{
		return new MinMax(int.Parse(segs[0]), int.Parse(segs[1]));
	}

	public void WriteTo(BinaryWriter writer, MinMax value)
	{
		writer.Write(value.Min);
		writer.Write(value.Max);
	}

	public MinMax ReadFrom(BinaryReader reader)
	{
		int min = reader.ReadInt32();
		int max = reader.ReadInt32();
		return new MinMax(min, max);
	}

	public string ToString(MinMax value)
	{
		return $"{value.Min}, {value.Max}";
	}
}
