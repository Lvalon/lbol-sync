using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class ReimuSilenceSe : StatusEffect
{
	[UsedImplicitly]
	public DamageInfo Damage => DamageInfo.Attack(Level);

	protected override void OnAdded(Unit unit)
	{
		if (Limit <= 0)
		{
			Debug.LogError(DebugName + "'s limit not provide, set to 3 (default)");
			Limit = 3;
		}
		Count = Limit;
		HandleOwnerEvent(Battle.CardDrawn, OnCardDrawn);
	}

	private void OnCardDrawn(CardEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Cause != ActionCause.TurnStart)
		{
			int count = Count - 1;
			Count = count;
			if (Count <= 0)
			{
				DamageAction damageAction = new DamageAction(Owner, Battle.AllAliveEnemies, DamageInfo.Attack(Level), "梦想封印寂");
				React(damageAction);
				React(new StatisticalTotalDamageAction(new DamageAction[1] { damageAction }));
				Count = Limit;
			}
		}
	}
}
