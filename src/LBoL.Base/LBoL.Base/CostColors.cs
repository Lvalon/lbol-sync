using System;
using System.Collections.Generic;
using LBoL.Base.Extensions;

namespace LBoL.Base;

public static class CostColors
{
	private static readonly string[] Names = new string[18]
	{
		"Any", "White", "Blue", "Black", "Red", "Green", "Colorless", "Philosophy", "WorU", "WorB",
		"WorR", "WorG", "UorB", "UorR", "UorG", "BorR", "BorG", "RorG"
	};

	private static readonly string[] ShortNames = new string[18]
	{
		"1", "W", "U", "B", "R", "G", "C", "P", "W/U", "W/B",
		"W/R", "W/G", "U/B", "U/R", "U/G", "B/R", "B/G", "R/G"
	};

	private static readonly char?[] SingleShortNames = new char?[8] { '1', 'W', 'U', 'B', 'R', 'G', 'C', 'P' };

	private static readonly CostColor?[] ColorTable = new CostColor?[18]
	{
		CostColor.Any,
		CostColor.White,
		CostColor.Blue,
		CostColor.Black,
		CostColor.Red,
		CostColor.Green,
		CostColor.Colorless,
		CostColor.Philosophy,
		CostColor.WorU,
		CostColor.WorB,
		CostColor.WorR,
		CostColor.WorG,
		CostColor.UorB,
		CostColor.UorR,
		CostColor.UorG,
		CostColor.BorR,
		CostColor.BorG,
		CostColor.RorG
	};

	public static readonly IReadOnlyList<CostColor> WUBRG = new CostColor[5]
	{
		CostColor.White,
		CostColor.Blue,
		CostColor.Black,
		CostColor.Red,
		CostColor.Green
	}.AsReadOnly();

	public static readonly IReadOnlyList<CostColor> WUBRGP = new CostColor[6]
	{
		CostColor.White,
		CostColor.Blue,
		CostColor.Black,
		CostColor.Red,
		CostColor.Green,
		CostColor.Philosophy
	}.AsReadOnly();

	public static readonly IReadOnlyList<CostColor> WUBRGC = new CostColor[6]
	{
		CostColor.White,
		CostColor.Blue,
		CostColor.Black,
		CostColor.Red,
		CostColor.Green,
		CostColor.Colorless
	}.AsReadOnly();

	public static readonly IReadOnlyList<CostColor> WUBRGCP = new CostColor[7]
	{
		CostColor.White,
		CostColor.Blue,
		CostColor.Black,
		CostColor.Red,
		CostColor.Green,
		CostColor.Colorless,
		CostColor.Philosophy
	}.AsReadOnly();

	public static readonly IReadOnlyList<CostColor> AWUBRGCP = new CostColor[8]
	{
		CostColor.Any,
		CostColor.White,
		CostColor.Blue,
		CostColor.Black,
		CostColor.Red,
		CostColor.Green,
		CostColor.Colorless,
		CostColor.Philosophy
	}.AsReadOnly();

	public static readonly IReadOnlyList<CostColor> Colors = WUBRGCP;

	public static readonly IReadOnlyList<CostColor> TrivialColors = WUBRG;

	public static readonly IReadOnlyList<CostColor> SingleColors = WUBRGC;

	public static readonly IReadOnlyList<CostColor> TrivialColorsWithPhilosophy = WUBRGP;

	public static readonly IReadOnlyList<CostColor> ColorsWithAny = AWUBRGCP;

	private static CostColor? TryGetByIndex(int index)
	{
		if (index >= 0 && index < ColorTable.Length)
		{
			return ColorTable[index];
		}
		return null;
	}

	public static CostColor Parse(string value)
	{
		return TryGetByIndex(CollectionsExtensions.IndexOf(Names, value)) ?? throw new ArgumentException(value + " is not a valid CostColor");
	}

	public static bool TryParse(string value, out CostColor result)
	{
		CostColor? costColor = TryGetByIndex(CollectionsExtensions.IndexOf(Names, value));
		if (costColor.HasValue)
		{
			CostColor valueOrDefault = costColor.GetValueOrDefault();
			result = valueOrDefault;
			return true;
		}
		result = CostColor.Any;
		return false;
	}

	public static string GetShortName(CostColor color)
	{
		return ShortNames[(int)color] ?? throw new ArgumentException(string.Format("Invalid {0}: {1}", "CostColor", color));
	}

	public static string GetLongName(CostColor color)
	{
		return Names[(int)color] ?? throw new ArgumentException(string.Format("Invalid {0}: {1}", "CostColor", color));
	}

	public static CostColor? FromShortName(string name)
	{
		int num = CollectionsExtensions.IndexOf(ShortNames, name);
		if (num < 0)
		{
			return null;
		}
		return ColorTable[num];
	}
}
