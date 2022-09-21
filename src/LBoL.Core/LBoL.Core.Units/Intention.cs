using System;
using LBoL.Core.Attributes;
using LBoL.Core.Intentions;

namespace LBoL.Core.Units;

[Localizable]
public abstract class Intention
{
	public abstract IntentionType Type { get; }

	protected string BaseName => LocalizeProperty("Name");

	public virtual string Name => BaseName;

	protected string BaseDescription => LocalizeProperty("Description", decorated: true);

	public virtual string Description => BaseDescription;

	public EnemyUnit Source { get; private set; }

	public string MoveName { get; private set; }

	public event Action Activating;

	protected string LocalizeProperty(string key, bool decorated = false, bool required = true)
	{
		return TypeFactory<Intention>.LocalizeProperty(GetType().Name, key, decorated, required);
	}

	internal Intention SetSource(EnemyUnit unit)
	{
		Source = unit;
		return this;
	}

	public Intention WithMoveName(string moveName)
	{
		MoveName = moveName;
		return this;
	}

	protected int CalculateDamage(int damage)
	{
		EnemyUnit source = Source;
		return source.Battle.CalculateDamage(source, source, source.Battle.Player, DamageInfo.Attack(damage));
	}

	public void NotifyActivating()
	{
		Activating?.Invoke();
	}

	public static Intention Attack(int damage, int times, bool isAccuracy = false)
	{
		AttackIntention attackIntention = TypeFactory<Intention>.CreateInstance<AttackIntention>();
		attackIntention.Damage = damage;
		attackIntention.Times = times;
		attackIntention.IsAccuracy = isAccuracy;
		return attackIntention;
	}

	public static Intention Attack(int damage, bool isAccuracy = false)
	{
		AttackIntention attackIntention = TypeFactory<Intention>.CreateInstance<AttackIntention>();
		attackIntention.Damage = damage;
		attackIntention.IsAccuracy = isAccuracy;
		return attackIntention;
	}

	public static Intention Defend()
	{
		return TypeFactory<Intention>.CreateInstance<DefendIntention>();
	}

	public static Intention Graze()
	{
		return TypeFactory<Intention>.CreateInstance<GrazeIntention>();
	}

	public static Intention PositiveEffect()
	{
		return TypeFactory<Intention>.CreateInstance<PositiveEffectIntention>();
	}

	public static Intention NegativeEffect()
	{
		return TypeFactory<Intention>.CreateInstance<NegativeEffectIntention>();
	}

	public static Intention Spawn()
	{
		return TypeFactory<Intention>.CreateInstance<SpawnIntention>();
	}

	public static Intention Sleep()
	{
		return TypeFactory<Intention>.CreateInstance<SleepIntention>();
	}

	public static Intention Stun()
	{
		return TypeFactory<Intention>.CreateInstance<StunIntention>();
	}

	public static Intention Escape()
	{
		return TypeFactory<Intention>.CreateInstance<EscapeIntention>();
	}

	public static Intention Explode(int damage)
	{
		ExplodeIntention explodeIntention = TypeFactory<Intention>.CreateInstance<ExplodeIntention>();
		explodeIntention.Damage = damage;
		return explodeIntention;
	}

	public static Intention ExplodeAlly()
	{
		return TypeFactory<Intention>.CreateInstance<ExplodeAllyIntention>();
	}

	public static Intention Charge()
	{
		return TypeFactory<Intention>.CreateInstance<ChargeIntention>();
	}

	public static Intention AddCard()
	{
		return TypeFactory<Intention>.CreateInstance<AddCardIntention>();
	}

	public static Intention Heal()
	{
		return TypeFactory<Intention>.CreateInstance<HealIntention>();
	}

	public static Intention Repair()
	{
		return TypeFactory<Intention>.CreateInstance<RepairIntention>();
	}

	public static Intention CountDown(int counter)
	{
		CountDownIntention countDownIntention = TypeFactory<Intention>.CreateInstance<CountDownIntention>();
		countDownIntention.Counter = counter;
		return countDownIntention;
	}

	public static Intention SpellCard(string name, int? damage, bool isAccuracy)
	{
		SpellCardIntention spellCardIntention = TypeFactory<Intention>.CreateInstance<SpellCardIntention>();
		spellCardIntention.MoveName = name;
		spellCardIntention.Damage = damage;
		spellCardIntention.IsAccuracy = isAccuracy;
		return spellCardIntention;
	}

	public static Intention SpellCard(string name, int? damage = null, int? times = null, bool isAccuracy = false)
	{
		SpellCardIntention spellCardIntention = TypeFactory<Intention>.CreateInstance<SpellCardIntention>();
		spellCardIntention.MoveName = name;
		spellCardIntention.Damage = damage;
		spellCardIntention.Times = times;
		spellCardIntention.IsAccuracy = isAccuracy;
		return spellCardIntention;
	}

	public static Intention SpellCard(string name, string iconName, int? damage = null, int? times = null, bool isAccuracy = false)
	{
		SpellCardIntention spellCardIntention = TypeFactory<Intention>.CreateInstance<SpellCardIntention>();
		spellCardIntention.MoveName = name;
		spellCardIntention.Damage = damage;
		spellCardIntention.Times = times;
		spellCardIntention.IconName = iconName;
		spellCardIntention.IsAccuracy = isAccuracy;
		return spellCardIntention;
	}

	public static Intention Unknown()
	{
		return TypeFactory<Intention>.CreateInstance<UnknownIntention>();
	}
}
