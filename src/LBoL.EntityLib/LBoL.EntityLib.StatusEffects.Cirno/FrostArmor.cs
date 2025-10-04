using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class FrostArmor : StatusEffect
{
	public override string UnitEffectName => "Hanbinjia";

	private void CheckAchievement()
	{
		if (Level >= 99 && Owner is PlayerUnit && GameRun.IsAutoSeed && GameRun.JadeBoxes.Empty())
		{
			GameRun.AchievementHandler.UnlockAchievement(AchievementKey.FrostArmor);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		React(new CastBlockShieldAction(Owner, Level, 0, BlockShieldType.Direct, cast: false));
		ReactOwnerEvent(Owner.TurnStarted, OnTurnStarted);
		ReactOwnerEvent(Owner.DamageReceived, OnDamageReceived);
		CheckAchievement();
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs args)
	{
		if (Battle != null && !Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, Level, 0, BlockShieldType.Direct, cast: false);
			int level = Level - 1;
			Level = level;
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f)
		{
			int level = Level - 1;
			Level = level;
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool flag = base.Stack(other);
		if (flag)
		{
			CheckAchievement();
			React(new CastBlockShieldAction(Owner, other.Level, 0, BlockShieldType.Direct, cast: false));
		}
		return flag;
	}
}
