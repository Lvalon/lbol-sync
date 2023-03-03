using System;
using System.IO;
using Untitled.ConfigDataBuilder.Base;

namespace LBoL.Base;

public sealed class CostColorConverter : IConfigValueConverter<CostColor>
{
	public CostColor Parse(string value)
	{
		if (value != null)
		{
			string text = value;
			text = text.Trim();
			if (CostColors.TryParse(text, out var result))
			{
				return result;
			}
			int length = text.Length;
			if (length == 1 || length == 3)
			{
				CostColor? costColor = CostColors.FromShortName(text);
				if (costColor.HasValue)
				{
					return costColor.GetValueOrDefault();
				}
			}
		}
		throw new InvalidCastException("Cannot convert '" + value + "'(" + (value?.GetType().Name ?? "null") + ") to CostColor");
	}

	public void WriteTo(BinaryWriter writer, CostColor value)
	{
		writer.Write((int)value);
	}

	public CostColor ReadFrom(BinaryReader reader)
	{
		return (CostColor)reader.ReadInt32();
	}

	public string ToString(CostColor value)
	{
		return value.ToShortName().ToString();
	}
}
