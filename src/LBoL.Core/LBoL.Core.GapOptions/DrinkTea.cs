using System.Text;
using JetBrains.Annotations;
using LBoL.Base;

namespace LBoL.Core.GapOptions;

[UsedImplicitly]
public sealed class DrinkTea : GapOption
{
	public override GapOptionType Type => GapOptionType.DrinkTea;

	[UsedImplicitly]
	public int Rate { get; internal set; }

	public int Value { get; internal set; }

	public int AdditionalHeal { get; internal set; }

	public int AdditionalPower { get; internal set; }

	public int AdditionalCardReward { get; internal set; }

	[UsedImplicitly]
	public int CardCount => 5;

	private string AdditionalHealText => LocalizeProperty("AdditionalHeal");

	private string AdditionalPowerText => LocalizeProperty("AdditionalPower");

	private string AdditionalCardRewardText => LocalizeProperty("AdditionalCardReward");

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
