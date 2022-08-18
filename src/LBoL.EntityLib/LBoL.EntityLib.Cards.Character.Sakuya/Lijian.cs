using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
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
		EnemyUnit targets = selector.GetEnemy(Battle);
		yield return new ApplyStatusEffectAction<Graze>(Battle.Player, Value1);
		yield return new DamageAction(Battle.Player, targets, Damage, GunName);
	}
}
