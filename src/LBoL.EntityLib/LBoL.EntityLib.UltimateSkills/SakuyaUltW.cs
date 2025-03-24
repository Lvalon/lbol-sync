using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class SakuyaUltW : UltimateSkill
{
	public SakuyaUltW()
	{
		TargetType = TargetType.SingleEnemy;
		GunName = "SakuyaSpell1";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		EnemyUnit enemy = selector.GetEnemy(Battle);
		yield return new DamageAction(Owner, enemy, Damage, GunName);
		if (!Battle.BattleShouldEnd)
		{
			yield return new AddCardsToHandAction(Library.CreateCards<Knife>(Value1));
		}
	}
}
