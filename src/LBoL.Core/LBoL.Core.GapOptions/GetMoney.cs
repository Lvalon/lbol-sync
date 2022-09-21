using JetBrains.Annotations;
using LBoL.Base;

namespace LBoL.Core.GapOptions;

[UsedImplicitly]
public sealed class GetMoney : GapOption
{
	public override GapOptionType Type => GapOptionType.GetMoney;

	[UsedImplicitly]
	public int Value { get; set; }
}
