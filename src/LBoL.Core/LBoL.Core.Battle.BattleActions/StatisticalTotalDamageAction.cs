using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core.Battle.BattleActions;

public sealed class StatisticalTotalDamageAction : EventBattleAction<StatisticalDamageEventArgs>
{
	private class UnitComparer : IComparer<Unit>
	{
		public int Compare(Unit a, Unit b)
		{
			return UnitOrder(a).CompareTo(UnitOrder(b));
		}
	}

	private static int UnitOrder(Unit unit)
	{
		if (unit != null)
		{
			if (!(unit is PlayerUnit))
			{
				if (unit is EnemyUnit enemyUnit)
				{
					return enemyUnit.Index + 100;
				}
				throw new ArgumentOutOfRangeException("unit", unit, null);
			}
			return 1;
		}
		return 0;
	}

	internal StatisticalTotalDamageAction(IEnumerable<DamageAction> allBattleActions)
	{
		Unit unit = null;
		SortedDictionary<Unit, IReadOnlyList<DamageEventArgs>> sortedDictionary = new SortedDictionary<Unit, IReadOnlyList<DamageEventArgs>>(new UnitComparer());
		foreach (DamageEventArgs item in allBattleActions.SelectMany((DamageAction a) => a.DamageArgs))
		{
			if (item.IsCanceled)
			{
				continue;
			}
			if (unit != null)
			{
				if (unit != item.Source)
				{
					Debug.LogError("StatisticalTotalDamage has multiple source " + unit.DebugName + " and " + item.Source.DebugName);
				}
			}
			else
			{
				unit = item.Source;
			}
			if (!sortedDictionary.TryGetValue(item.Target, out var value))
			{
				value = new List<DamageEventArgs>();
				sortedDictionary.Add(item.Target, value);
			}
			((List<DamageEventArgs>)value).Add(item);
		}
		Args = new StatisticalDamageEventArgs
		{
			DamageSource = unit,
			ArgsTable = sortedDictionary,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Main", () =>
		{
			Battle.StatisticalTotalDamage(Args.DamageSource, Args.ArgsTable);
		}, hasViewer: true);
		yield return CreatePhase("Dealt", () =>
		{
			Args.DamageSource.StatisticalTotalDamageDealt.Execute(Args);
		});
		foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item in Args.ArgsTable)
		{
			var (target, _) = item;
			yield return CreatePhase("Received", () =>
			{
				target.StatisticalTotalDamageReceived.Execute(Args);
			});
		}
	}

	internal static IEnumerable<BattleAction> WrapReactorWithStats(IEnumerable<BattleAction> reactor, List<DamageAction> list)
	{
		foreach (BattleAction item2 in reactor)
		{
			if (item2 is DamageAction item)
			{
				list.Add(item);
			}
			yield return item2;
		}
	}
}
