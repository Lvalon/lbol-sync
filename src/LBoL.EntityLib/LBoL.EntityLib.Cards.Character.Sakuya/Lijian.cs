using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class Lijian : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		DecreaseBaseCost(ManaGroup.Anys(1));
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit enemy = selector.GetEnemy(Battle);
		yield return new DamageAction(Battle.Player, enemy, Damage, GunName);
		yield return new DrawManyCardAction(Value1);
	}
}
