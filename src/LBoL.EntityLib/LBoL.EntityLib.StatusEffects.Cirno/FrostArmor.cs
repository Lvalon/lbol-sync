using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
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

	protected override void OnAdded(Unit unit)
	{
		React(new CastBlockShieldAction(Owner, Level, 0, BlockShieldType.Direct, cast: false));
		ReactOwnerEvent(Owner.TurnStarted, OnTurnStarted);
		ReactOwnerEvent(Owner.DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs args)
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
		React(new CastBlockShieldAction(Owner, other.Level, 0, BlockShieldType.Direct, cast: false));
		return base.Stack(other);
	}
}
