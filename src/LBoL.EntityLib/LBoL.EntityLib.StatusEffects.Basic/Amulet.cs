using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Neutral.TwoColor;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class Amulet : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatusEffectAdding, OnStatusEffectAdding);
	}

	private IEnumerable<BattleAction> OnStatusEffectAdding(StatusEffectApplyEventArgs args)
	{
		if (Level <= 0)
		{
			Debug.LogError($"Activating {Owner.Name}'s {Name} with level = {Level}");
			yield break;
		}
		if (args.Effect is LockedOn)
		{
			TianziRockSe statusEffect = Owner.GetStatusEffect<TianziRockSe>();
			if (statusEffect != null && statusEffect.Limit == 1)
			{
				yield break;
			}
		}
		if (args.Effect.Type == StatusEffectType.Negative && !args.IsCanceled)
		{
			int level = Level - 1;
			Level = level;
			args.CancelBy(this);
			NotifyActivating();
			yield return PerformAction.Sfx("Amulet");
			yield return PerformAction.SePop(Owner, args.Effect.Name);
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
