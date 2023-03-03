namespace LBoL.Base;

public static class CostColorExtensions
{
	public static string ToShortName(this CostColor color)
	{
		return CostColors.GetShortName(color);
	}

	public static string ToLongName(this CostColor color)
	{
		return CostColors.GetLongName(color);
	}
}
