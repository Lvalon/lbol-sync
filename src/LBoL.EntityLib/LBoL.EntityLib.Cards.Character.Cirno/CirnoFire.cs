using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CirnoFire : Card
{
	protected override ManaGroup AdditionalCost => Mana * -ColdEnemies;

	private int ColdEnemies
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.AllAliveEnemies.Count((EnemyUnit enemy) => enemy.HasStatusEffect<Cold>());
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Firepower>(Value1);
	}
}
