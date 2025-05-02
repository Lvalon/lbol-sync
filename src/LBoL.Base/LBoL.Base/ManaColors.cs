using System;
using System.Collections.Generic;
using LBoL.Base.Extensions;

namespace LBoL.Base;

public static class ManaColors
{
	private static readonly string[] Names = new string[9] { "Any", "White", "Blue", "Black", "Red", "Green", "Colorless", "Philosophy", "Hybrid" };

	private static readonly char?[] ShortNames = new char?[9] { '1', 'W', 'U', 'B', 'R', 'G', 'C', 'P', 'H' };

	private static readonly ManaColor?[] ColorTable = new ManaColor?[9]
	{
		ManaColor.Any,
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green,
		ManaColor.Colorless,
		ManaColor.Philosophy,
		ManaColor.Hybrid
	};

	public static readonly IReadOnlyList<ManaColor> WUBRG = new ManaColor[5]
	{
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> WUBRGP = new ManaColor[6]
	{
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green,
		ManaColor.Philosophy
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> WUBRGC = new ManaColor[6]
	{
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green,
		ManaColor.Colorless
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> WUBRGCP = new ManaColor[7]
	{
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green,
		ManaColor.Colorless,
		ManaColor.Philosophy
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> AWUBRGCP = new ManaColor[8]
	{
		ManaColor.Any,
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green,
		ManaColor.Colorless,
		ManaColor.Philosophy
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> WUBRGCH = new ManaColor[7]
	{
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green,
		ManaColor.Colorless,
		ManaColor.Hybrid
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> AWUBRGCPH = new ManaColor[9]
	{
		ManaColor.Any,
		ManaColor.White,
		ManaColor.Blue,
		ManaColor.Black,
		ManaColor.Red,
		ManaColor.Green,
		ManaColor.Colorless,
		ManaColor.Philosophy,
		ManaColor.Hybrid
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> Colors = WUBRGCP;

	public static readonly IReadOnlyList<ManaColor> ColorsTrivialReversed = new ManaColor[7]
	{
		ManaColor.Green,
		ManaColor.Red,
		ManaColor.Black,
		ManaColor.Blue,
		ManaColor.White,
		ManaColor.Colorless,
		ManaColor.Philosophy
	}.AsReadOnly();

	public static readonly IReadOnlyList<ManaColor> TrivialColors = WUBRG;

	public static readonly IReadOnlyList<ManaColor> SingleColors = WUBRGC;

	public static readonly IReadOnlyList<ManaColor> SingleColorsWithHybrid = WUBRGCH;

	public static readonly IReadOnlyList<ManaColor> TrivialColorsWithPhilosophy = WUBRGP;

	public static readonly IReadOnlyList<ManaColor> ColorsWithAny = AWUBRGCP;

	public static readonly IReadOnlyList<ManaColor> AllColorsWithHybrid = AWUBRGCPH;

	private static ManaColor? TryGetByIndex(int index)
	{
		if (index >= 0 && index < ColorTable.Length)
		{
			return ColorTable[index];
		}
		return null;
	}

	public static void GetLoopOrder(ManaColor firstIn, ManaColor secondIn, out ManaColor firstOut, out ManaColor secondOut)
	{
		if (firstIn == secondIn)
		{
			firstOut = (secondOut = firstIn);
			return;
		}
		if (firstIn < secondIn)
		{
			firstOut = firstIn;
			secondOut = secondIn;
		}
		else
		{
			firstOut = secondIn;
			secondOut = firstIn;
		}
		if ((firstOut == ManaColor.White && secondOut == ManaColor.Red) || (firstOut == ManaColor.White && secondOut == ManaColor.Green) || (firstOut == ManaColor.Blue && secondOut == ManaColor.Green))
		{
			ManaColor manaColor = secondOut;
			ManaColor manaColor2 = firstOut;
			firstOut = manaColor;
			secondOut = manaColor2;
		}
	}

	public static ManaColor Parse(string value)
	{
		return TryGetByIndex(CollectionsExtensions.IndexOf(Names, value)) ?? throw new ArgumentException(value + " is not a valid ManaColor");
	}

	public static bool TryParse(string value, out ManaColor result)
	{
		ManaColor? manaColor = TryGetByIndex(CollectionsExtensions.IndexOf(Names, value));
		if (manaColor.HasValue)
		{
			ManaColor valueOrDefault = manaColor.GetValueOrDefault();
			result = valueOrDefault;
			return true;
		}
		result = ManaColor.Any;
		return false;
	}

	public static char GetShortName(ManaColor color)
	{
		return ShortNames[(int)color] ?? throw new ArgumentException(string.Format("Invalid {0}: {1}", "ManaColor", color));
	}

	public static string GetLongName(ManaColor color)
	{
		return Names[(int)color] ?? throw new ArgumentException(string.Format("Invalid {0}: {1}", "ManaColor", color));
	}

	public static ManaColor? FromShortName(char name)
	{
		int num = CollectionsExtensions.IndexOf(ShortNames, char.ToUpperInvariant(name));
		if (num < 0)
		{
			return null;
		}
		return ColorTable[num];
	}
}
