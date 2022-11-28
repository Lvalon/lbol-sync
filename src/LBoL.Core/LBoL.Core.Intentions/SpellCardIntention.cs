using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class SpellCardIntention : Intention
{
	public override IntentionType Type => IntentionType.SpellCard;

	private string DamageDescription => LocalizeProperty("DamageDescription", decorated: true);

	private string MultiDamageDescription => LocalizeProperty("MultiDamageDescription", decorated: true);

	private string AccurateDamageDescription => LocalizeProperty("AccurateDamageDescription", decorated: true);

	private string AccurateMultiDamageDescription => LocalizeProperty("AccurateMultiDamageDescription", decorated: true);

	public string IconName { get; internal set; }

	public DamageInfo? Damage { get; internal set; }

	public int? Times { get; internal set; }

	public bool IsAccuracy { get; internal set; }

	public string DamageText
	{
		get
		{
			DamageInfo? damage = Damage;
			if (damage.HasValue)
			{
				DamageInfo valueOrDefault = damage.GetValueOrDefault();
				if (!(Times > 1))
				{
					return CalculateDamage(valueOrDefault).ToString();
				}
				return CalculateDamage(valueOrDefault) + "x" + Times;
			}
			return null;
		}
	}

	protected override string GetBaseDescription()
	{
		if (!Damage.HasValue)
		{
			return BaseDescription;
		}
		if (!IsAccuracy)
		{
			if (!(Times > 1))
			{
				return DamageDescription;
			}
			return MultiDamageDescription;
		}
		if (!(Times > 1))
		{
			return AccurateDamageDescription;
		}
		return AccurateMultiDamageDescription;
	}
}
