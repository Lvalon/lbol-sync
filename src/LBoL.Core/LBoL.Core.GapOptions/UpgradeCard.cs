using System.Text;
using JetBrains.Annotations;
using LBoL.Base;

namespace LBoL.Core.GapOptions;

[UsedImplicitly]
public sealed class UpgradeCard : GapOption
{
	public override GapOptionType Type => GapOptionType.UpgradeCard;

	public int Price { get; internal set; }

	private string AdditionalHealText => LocalizeProperty("PuzzleDescription");

	protected override string GetBaseDescription()
	{
		StringBuilder stringBuilder = new StringBuilder(base.GetBaseDescription());
		if (Price > 0)
		{
			stringBuilder.AppendLine().Append(AdditionalHealText);
		}
		return stringBuilder.ToString();
	}
}
