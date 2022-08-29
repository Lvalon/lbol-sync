using JetBrains.Annotations;
using LBoL.Core.Attributes;
using LBoL.Core.Helpers;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class SpellCardIntention : Intention
{
	public override IntentionType Type => IntentionType.SpellCard;

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string DamageDescription { get; set; }

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string MultiDamageDescription { get; set; }

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string AccurateDamageDescription { get; set; }

	[LocalizeProperty(IsDecorated = true)]
	[UsedImplicitly]
	private string AccurateMultiDamageDescription { get; set; }

	public string IconName { get; internal set; }

	public int? Damage { get; internal set; }

	public int? Times { get; internal set; }

	public bool IsAccuracy { get; internal set; }

	public string DamageText
	{
		get
		{
			if (!Damage.HasValue)
			{
				return null;
			}
			if (!(Times > 1))
			{
				return CalculateDamage(Damage.Value).ToString();
			}
			return CalculateDamage(Damage.Value) + "x" + Times;
		}
	}

	public override string Description
	{
		get
		{
			if (!Damage.HasValue)
			{
				return BaseDescription;
			}
			string format;
			if (IsAccuracy)
			{
				format = ((Times > 1) ? AccurateMultiDamageDescription : AccurateDamageDescription);
			}
			else
			{
				format = ((Times > 1) ? MultiDamageDescription : DamageDescription);
			}
			return format.RuntimeFormat((string key) =>
			{
				if (key == "Damage")
				{
					return UiUtils.WrapNormalValue(CalculateDamage(Damage.Value));
				}
				string result = ((key == "Times") ? (Times.HasValue ? UiUtils.WrapNormalValue(Times.Value) : "<null>") : "<null>");
				return result;
			});
		}
	}
}
