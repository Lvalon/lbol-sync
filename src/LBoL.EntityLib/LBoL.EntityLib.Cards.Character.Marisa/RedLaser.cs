using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class RedLaser : Card
{
	[UsedImplicitly]
	public DamageInfo OverdriveDamage => DamageInfo.Attack(RawDamage + Value1, IsAccuracy);

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Overdrive(Value2))
		{
			yield return OverdriveAction(Value2);
			yield return AttackAction(selector, OverdriveDamage);
		}
		else
		{
			yield return AttackAction(selector);
		}
	}
}
