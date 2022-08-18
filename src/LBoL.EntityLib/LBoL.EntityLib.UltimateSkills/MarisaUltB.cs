using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Marisa;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class MarisaUltB : UltimateSkill
{
	public MarisaUltB()
	{
		TargetType = TargetType.SingleEnemy;
		GunName = "魔药Spell";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		EnemyUnit enemy = selector.GetEnemy(Battle);
		yield return new DamageAction(Owner, enemy, Damage, GunName);
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<Potion>(Value1), DrawZoneTarget.Random);
		yield return new DrawManyCardAction(Value2);
	}
}
