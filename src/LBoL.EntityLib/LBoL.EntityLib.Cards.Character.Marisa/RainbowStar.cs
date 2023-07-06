using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class RainbowStar : Card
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
			return DamageInfo.Attack(RawDamage + SynergyAmount(valueOrDefault, ManaColor.Any) * Value1 + SynergyAmount(valueOrDefault, ManaColor.Philosophy) * Value2, IsAccuracy);
		}
		return DamageInfo.Attack(RawDamage, IsAccuracy);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector, CalculateDamage(consumingMana));
	}
}
