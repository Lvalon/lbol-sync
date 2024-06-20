using System.Linq;

namespace LBoL.Base;

public static class ManaGroupExtensions
{
	public static ManaGroup With(this ManaGroup source, int? any = null, int? white = null, int? blue = null, int? black = null, int? red = null, int? green = null, int? colorless = null, int? philosophy = null)
	{
		return new ManaGroup
		{
			Any = (any ?? source.Any),
			White = (white ?? source.White),
			Blue = (blue ?? source.Blue),
			Black = (black ?? source.Black),
			Red = (red ?? source.Red),
			Green = (green ?? source.Green),
			Colorless = (colorless ?? source.Colorless),
			Philosophy = (philosophy ?? source.Philosophy)
		};
	}

	public static ManaGroup WithAny(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.Any = value;
		return result;
	}

	public static ManaGroup WithWhite(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.White = value;
		return result;
	}

	public static ManaGroup WithBlue(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.Blue = value;
		return result;
	}

	public static ManaGroup WithBlack(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.Black = value;
		return result;
	}

	public static ManaGroup WithRed(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.Red = value;
		return result;
	}

	public static ManaGroup WithGreen(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.Green = value;
		return result;
	}

	public static ManaGroup WithColorless(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.Colorless = value;
		return result;
	}

	public static ManaGroup WithPhilosophy(this ManaGroup mana, int value)
	{
		ManaGroup result = mana;
		result.Philosophy = value;
		return result;
	}

	public static ManaGroup Purified(this ManaGroup mana)
	{
		mana.White = 0;
		mana.Blue = 0;
		mana.Black = 0;
		mana.Red = 0;
		mana.Green = 0;
		mana.Hybrid = 0;
		return mana;
	}

	public static ManaGroup CostToMana(this ManaGroup mana)
	{
		mana.Colorless += mana.Any;
		mana.Any = 0;
		mana.Philosophy += mana.Hybrid;
		mana.Hybrid = 0;
		return mana;
	}

	public static bool IsSubset(this ManaGroup mana, ManaGroup other)
	{
		if (mana.Hybrid > 0)
		{
			if (mana.HybridColor != other.HybridColor)
			{
				return false;
			}
			return ManaColors.AllColorsWithHybrid.All((ManaColor manaColor) => mana.GetValue(manaColor) <= other.GetValue(manaColor));
		}
		return ManaColors.ColorsWithAny.All((ManaColor manaColor) => mana.GetValue(manaColor) <= other.GetValue(manaColor));
	}

	public static bool IsSuperset(this ManaGroup mana, ManaGroup other)
	{
		if (other.Hybrid > 0)
		{
			if (mana.HybridColor != other.HybridColor)
			{
				return false;
			}
			return ManaColors.AllColorsWithHybrid.All((ManaColor manaColor) => mana.GetValue(manaColor) >= other.GetValue(manaColor));
		}
		return ManaColors.ColorsWithAny.All((ManaColor manaColor) => mana.GetValue(manaColor) >= other.GetValue(manaColor));
	}
}
