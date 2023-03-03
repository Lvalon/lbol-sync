using Untitled.ConfigDataBuilder.Base;

namespace LBoL.Base;

[ConfigValueConverter(typeof(CostColorConverter), new string[] { })]
public enum CostColor
{
	Any = 0,
	White = 1,
	Blue = 2,
	Black = 3,
	Red = 4,
	Green = 5,
	Colorless = 6,
	Philosophy = 7,
	WorU = 10,
	WorB = 11,
	WorR = 12,
	WorG = 13,
	UorB = 14,
	UorR = 15,
	UorG = 16,
	BorR = 17,
	BorG = 18,
	RorG = 19
}
