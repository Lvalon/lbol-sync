using System.Collections.Generic;
using System.Linq;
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
public sealed class SynergySe : StatusEffect
{
	private const string GunSingle = "Instant";

	private const string GunMulti = "Instant";

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.StatisticalTotalDamageDealt, OnStatisticalDamageDealt);
	}

	private IEnumerable<BattleAction> OnStatisticalDamageDealt(StatisticalDamageEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		bool flag = false;
		Unit key;
		IReadOnlyList<DamageEventArgs> value;
		foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item2 in args.ArgsTable)
		{
			item2.Deconstruct(out key, out value);
			if (value.Any((DamageEventArgs damageAgs) =>
			{
				DamageInfo damageInfo = damageAgs.DamageInfo;
				return damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f;
			}))
			{
				flag = true;
				break;
			}
		}
		List<Unit> list = new List<Unit>();
		foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item3 in args.ArgsTable)
		{
			item3.Deconstruct(out key, out value);
			Unit item = key;
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		list = list.Where((Unit target) => target.IsAlive).ToList();
		if (flag && list.NotEmpty())
		{
			yield return new DamageAction(Owner, list, DamageInfo.Reaction(Level), (list.Count > 1) ? "Instant" : "Instant");
			if (!Battle.BattleShouldEnd)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
