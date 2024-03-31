using Untitled.ConfigDataBuilder.Base;

namespace LBoL.Base;

[ConfigValueConverter(typeof(CostColorConverter), new string[] { })]
public enum CostColor
{
	Any,
	White,
	Blue,
	Black,
	Red,
	Green,
	Colorless,
	Philosophy,
	WorU,
	WorB,
	WorR,
	WorG,
	UorB,
	UorR,
	UorG,
	BorR,
	BorG,
	RorG
}
