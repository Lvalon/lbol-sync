using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class JunkoColor : StatusEffect
{
	private Junko _junko;

	[UsedImplicitly]
	public UnitName JunkoName => _junko.GetName();

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	private string ExtraDescription2 => LocalizeProperty("ExtraDescription2", decorated: true);

	protected override string GetBaseDescription()
	{
		int level = Level;
		if (level < 3)
		{
			if (level == 2)
			{
				return ExtraDescription;
			}
			return base.GetBaseDescription();
		}
		return ExtraDescription2;
	}

	protected override void OnAdded(Unit unit)
	{
		_junko = (Junko)Battle.AllAliveEnemies.FirstOrDefault((EnemyUnit enemy) => enemy is Junko);
		ReactOwnerEvent(Battle.ManaGained, OnManaGained);
	}

	private IEnumerable<BattleAction> OnManaGained(ManaEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		Junko junko = _junko;
		if (junko == null || !junko.IsAlive)
		{
			yield break;
		}
		ManaGroup value = args.Value;
		if (value.Philosophy <= 0)
		{
			yield break;
		}
		Count += value.Philosophy;
		int level = GetLevel(Count);
		if (level <= Level)
		{
			yield break;
		}
		Level = level;
		NotifyActivating();
		foreach (BattleAction item in _junko.JunkoColorActions(Level))
		{
			yield return item;
		}
	}

	private static int GetLevel(int count)
	{
		if (count < 40)
		{
			if (count > 0)
			{
				if (count < 10)
				{
					return 2;
				}
				return 3;
			}
			return 1;
		}
		if (count < 100)
		{
			return 4;
		}
		return 5;
	}
}
