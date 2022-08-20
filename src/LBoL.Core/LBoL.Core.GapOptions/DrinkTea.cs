using System.Text;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Attributes;

namespace LBoL.Core.GapOptions;

[UsedImplicitly]
public sealed class DrinkTea : GapOption
{
	public override GapOptionType Type => GapOptionType.DrinkTea;

	public int Rate { get; internal set; }

	public int Value { get; internal set; }

	public int AdditionalHeal { get; internal set; }

	public int AdditionalPower { get; internal set; }

	public int AdditionalCardReward { get; internal set; }

	[UsedImplicitly]
	[LocalizeProperty(Name = "AdditionalHeal")]
	internal string AdditionalHealText { get; set; }

	[UsedImplicitly]
	[LocalizeProperty(Name = "AdditionalPower")]
	internal string AdditionalPowerText { get; set; }

	[LocalizeProperty(Name = "AdditionalCardReward")]
	[UsedImplicitly]
	internal string AdditionalCardRewardText { get; set; }

	protected override string GetBaseDescription()
	{
		StringBuilder stringBuilder = new StringBuilder(base.GetBaseDescription());
		if (AdditionalHeal > 0)
		{
			stringBuilder.AppendLine().Append(AdditionalHealText);
		}
		if (AdditionalPower > 0)
		{
			stringBuilder.AppendLine().Append(AdditionalPowerText);
		}
		if (AdditionalCardReward > 0)
		{
			stringBuilder.AppendLine().Append(AdditionalCardRewardText);
		}
		return stringBuilder.ToString();
	}
}
