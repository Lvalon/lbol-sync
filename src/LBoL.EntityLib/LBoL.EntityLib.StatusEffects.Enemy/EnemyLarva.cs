using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class EnemyLarva : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		React(PerformAction.Sfx("FairySupport"));
		React(PerformAction.Effect(Owner, "LarvaFairy"));
		React(new AddCardsToHandAction(Library.CreateCard<LarvaCure>()));
		ReactOwnerEvent(Owner.StatisticalTotalDamageReceived, OnOwnerStatisticalTotalDamageReceived);
	}

	private IEnumerable<BattleAction> OnOwnerStatisticalTotalDamageReceived(StatisticalDamageEventArgs totalArgs)
	{
		if (!Owner.IsAlive)
		{
			yield break;
		}
		foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item in totalArgs.ArgsTable)
		{
			var (target, source) = item;
			int num = source.Count((DamageEventArgs args) =>
			{
				if (target == Owner && args.Source == Battle.Player)
				{
					DamageInfo damageInfo = args.DamageInfo;
					if (damageInfo.DamageType == DamageType.Attack)
					{
						return damageInfo.Amount > 0f;
					}
					return false;
				}
				return false;
			});
			if (num > 0)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<Poison>(Battle.Player, num * Level);
			}
		}
	}
}
