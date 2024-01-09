using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Colorless;

[UsedImplicitly]
public sealed class FengjiAttack : Card
{
	[UsedImplicitly]
	public override DamageInfo Damage => CalculateDamage(PendingManaUsage);

	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return pooledMana;
	}

	private DamageInfo CalculateDamage(ManaGroup? manaGroup)
	{
		if (manaGroup.HasValue)
		{
			ManaGroup valueOrDefault = manaGroup.GetValueOrDefault();
			return DamageInfo.Attack(RawDamage + SynergyAmount(valueOrDefault, ManaColor.Colorless) * Value1, IsAccuracy);
		}
		return DamageInfo.Attack(RawDamage, IsAccuracy);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value2);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, CalculateDamage(consumingMana), gunPair);
		}
	}
}
