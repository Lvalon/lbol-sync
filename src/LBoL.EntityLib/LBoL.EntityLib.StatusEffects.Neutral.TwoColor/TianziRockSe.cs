using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class TianziRockSe : StatusEffect
{
	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	protected override IEnumerable<string> RelativeEffects
	{
		get
		{
			if (Limit != 1)
			{
				return null;
			}
			return new string[1] { "LockedOn" };
		}
	}

	protected override string GetBaseDescription()
	{
		if (Limit != 1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
		ReactOwnerEvent(unit.StatusEffectAdding, OnStatusEffectAdding);
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = damageInfo.ReduceBy(Level);
			args.AddModifier(this);
		}
	}

	private IEnumerable<BattleAction> OnStatusEffectAdding(StatusEffectApplyEventArgs args)
	{
		if (Limit == 1 && args.Effect is LockedOn)
		{
			args.CancelBy(this);
			NotifyActivating();
			yield return PerformAction.Sfx("Amulet");
			yield return PerformAction.SePop(Owner, args.Effect.Name);
		}
	}
}
