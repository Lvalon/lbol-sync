using System;
using System.IO;
using Untitled.ConfigDataBuilder.Base;

namespace LBoL.Base;

public sealed class ManaColorConverter : IConfigValueConverter<ManaColor>
{
	public ManaColor Parse(string value)
	{
		if (value != null)
		{
			string text = value;
			text = text.Trim();
			if (ManaColors.TryParse(text, out var result))
			{
				return result;
			}
			if (text.Length == 1)
			{
				ManaColor? manaColor = ManaColors.FromShortName(text[0]);
				if (manaColor.HasValue)
				{
					return manaColor.GetValueOrDefault();
				}
			}
		}
		throw new InvalidCastException("Cannot convert '" + value + "'(" + (value?.GetType().Name ?? "null") + ") to ManaColor");
	}

	public void WriteTo(BinaryWriter writer, ManaColor value)
	{
		writer.Write((int)value);
	}

	public ManaColor ReadFrom(BinaryReader reader)
	{
		return (ManaColor)reader.ReadInt32();
	}

	public string ToString(ManaColor value)
	{
		return value.ToShortName().ToString();
	}
}
