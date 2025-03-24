using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Firepower : StatusEffect, IOpposing<FirepowerNegative>
{
	private void CheckAchievement()
	{
		if (Level >= 50 && Owner is PlayerUnit && GameRun.IsAutoSeed && GameRun.JadeBoxes.Empty())
		{
			GameRun.AchievementHandler.UnlockAchievement(AchievementKey.Firepower);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		CheckAchievement();
	}

	public override bool Stack(StatusEffect other)
	{
		bool flag = base.Stack(other);
		if (flag)
		{
			CheckAchievement();
		}
		return flag;
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.IncreaseBy(Level);
			args.AddModifier(this);
		}
	}

	public OpposeResult Oppose(FirepowerNegative other)
	{
		if (Level < other.Level)
		{
			other.Level -= Level;
			return OpposeResult.KeepOther;
		}
		if (Level == other.Level)
		{
			return OpposeResult.Neutralize;
		}
		Level -= other.Level;
		return OpposeResult.KeepSelf;
	}
}
