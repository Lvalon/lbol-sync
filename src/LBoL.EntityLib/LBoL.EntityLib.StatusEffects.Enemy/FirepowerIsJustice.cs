using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class FirepowerIsJustice : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.StatusEffectAdded, OnPlayerStatusEffectAdded);
		ReactOwnerEvent(Battle.Player.StatusEffectRemoved, OnPlayerStatusEffectRemoved);
	}

	private IEnumerable<BattleAction> OnPlayerStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		StatusEffect effect = args.Effect;
		if (effect is TempFirepower || effect is TempFirepowerNegative)
		{
			int num = (Battle.Player.GetStatusEffect<TempFirepower>()?.Level ?? 0) - (Battle.Player.GetStatusEffect<TempFirepowerNegative>()?.Level ?? 0);
			int num2 = Owner.GetStatusEffect<TempFirepower>()?.Level ?? 0;
			if (num2 < num)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<TempFirepower>(Owner, num - num2);
			}
		}
		effect = args.Effect;
		if (effect is Firepower || effect is FirepowerNegative)
		{
			int num3 = (Battle.Player.GetStatusEffect<Firepower>()?.Level ?? 0) - (Battle.Player.GetStatusEffect<FirepowerNegative>()?.Level ?? 0);
			int num4 = Owner.GetStatusEffect<Firepower>()?.Level ?? 0;
			if (num4 < num3)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<Firepower>(Owner, num3 - num4);
			}
		}
	}

	private IEnumerable<BattleAction> OnPlayerStatusEffectRemoved(StatusEffectEventArgs args)
	{
		StatusEffect effect = args.Effect;
		if (effect is TempFirepower || effect is TempFirepowerNegative)
		{
			int num = (Battle.Player.GetStatusEffect<TempFirepower>()?.Level ?? 0) - (Battle.Player.GetStatusEffect<TempFirepowerNegative>()?.Level ?? 0);
			int num2 = Owner.GetStatusEffect<TempFirepower>()?.Level ?? 0;
			if (num2 < num)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<TempFirepower>(Owner, num - num2);
			}
		}
		effect = args.Effect;
		if (effect is Firepower || effect is FirepowerNegative)
		{
			int num3 = (Battle.Player.GetStatusEffect<Firepower>()?.Level ?? 0) - (Battle.Player.GetStatusEffect<FirepowerNegative>()?.Level ?? 0);
			int num4 = Owner.GetStatusEffect<Firepower>()?.Level ?? 0;
			if (num4 < num3)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<Firepower>(Owner, num3 - num4);
			}
		}
	}
}
