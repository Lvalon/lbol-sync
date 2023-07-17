using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Reimu;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class ReimuUltW : UltimateSkill
{
	[UsedImplicitly]
	public ShieldInfo Shield => new ShieldInfo(Value2);

	public ReimuUltW()
	{
		TargetType = TargetType.AllEnemies;
		GunName = "ReimuSpell2";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		Unit[] targets = selector.GetUnits(Battle);
		yield return PerformAction.Spell(Owner, "八方鬼缚阵");
		yield return new CastBlockShieldAction(Owner, Owner, Shield, cast: false);
		yield return new DamageAction(Owner, targets, Damage, GunName);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		Unit[] array = targets;
		foreach (Unit unit in array)
		{
			if (unit.IsAlive)
			{
				yield return new ApplyStatusEffectAction<Weak>(unit, null, Value1);
			}
		}
		yield return new AddCardsToHandAction(Library.CreateCard<YinyangCard>());
	}
}
