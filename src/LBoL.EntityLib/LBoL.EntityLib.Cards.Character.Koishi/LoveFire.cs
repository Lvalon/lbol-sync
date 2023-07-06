using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class LoveFire : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	public ManaGroup SavedMana { get; set; } = ManaGroup.Empty;

	[UsedImplicitly]
	public override DamageInfo Damage => CalculateDamage(PendingManaUsage);

	protected override string GetBaseDescription()
	{
		if (Battle == null)
		{
			return base.GetBaseDescription();
		}
		if (!(SavedMana == ManaGroup.Empty))
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return pooledMana;
	}

	private DamageInfo CalculateDamage(ManaGroup? manaGroup)
	{
		if (manaGroup.HasValue)
		{
			ManaGroup valueOrDefault = manaGroup.GetValueOrDefault();
			return DamageInfo.Attack(RawDamage + (SynergyAmount(valueOrDefault, ManaColor.Any) - 1) * Value1);
		}
		return DamageInfo.Attack(RawDamage, IsAccuracy);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector, CalculateDamage(consumingMana));
		if (SavedMana != ManaGroup.Empty)
		{
			yield return new GainManaAction(SavedMana);
		}
		SavedMana = consumingMana;
	}
}
