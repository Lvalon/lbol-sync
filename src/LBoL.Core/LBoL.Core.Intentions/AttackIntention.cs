using JetBrains.Annotations;
using LBoL.Core.Attributes;
using LBoL.Core.Helpers;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class AttackIntention : Intention
{
	public override IntentionType Type => IntentionType.Attack;

	[LocalizeProperty(IsDecorated = true)]
	[UsedImplicitly]
	private string MultiDamageDescription { get; set; }

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string AccurateDescription { get; set; }

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string AccurateMultiDamageDescription { get; set; }

	public int Damage { get; internal set; }

	public int? Times { get; internal set; }

	public bool IsAccuracy { get; internal set; }

	public string DamageText
	{
		get
		{
			if (!(Times > 1))
			{
				return CalculateDamage(Damage).ToString();
			}
			return CalculateDamage(Damage) + "x" + Times;
		}
	}

	public override string Description
	{
		get
		{
			string format;
			if (IsAccuracy)
			{
				format = ((Times > 1) ? AccurateMultiDamageDescription : AccurateDescription);
			}
			else
			{
				format = ((Times > 1) ? MultiDamageDescription : BaseDescription);
			}
			return format.RuntimeFormat((string key) =>
			{
				if (key == "Damage")
				{
					return UiUtils.WrapNormalValue(CalculateDamage(Damage));
				}
				string result = ((key == "Times") ? (Times.HasValue ? UiUtils.WrapNormalValue(Times.Value) : "<null>") : "<null>");
				return result;
			});
		}
	}
}
