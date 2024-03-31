using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class AttackIntention : Intention
{
	public override IntentionType Type => IntentionType.Attack;

	private string MultiDamageDescription => LocalizeProperty("MultiDamageDescription", decorated: true);

	private string AccurateDescription => LocalizeProperty("AccurateDescription", decorated: true);

	private string AccurateMultiDamageDescription => LocalizeProperty("AccurateMultiDamageDescription", decorated: true);

	public DamageInfo Damage { get; internal set; }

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

	public int TotalDamage
	{
		get
		{
			if (!(Times > 1))
			{
				return CalculateDamage(Damage);
			}
			return CalculateDamage(Damage) * Times.Value;
		}
	}

	protected override string GetBaseDescription()
	{
		if (!IsAccuracy)
		{
			if (!(Times > 1))
			{
				return BaseDescription;
			}
			return MultiDamageDescription;
		}
		if (!(Times > 1))
		{
			return AccurateDescription;
		}
		return AccurateMultiDamageDescription;
	}
}
