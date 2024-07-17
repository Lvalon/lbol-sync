using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class KnifeAim : Card
{
	public override bool DiscardCard => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		EnemyUnit enemy = selector.SelectedEnemy;
		yield return DebuffAction<LockedOn>(enemy, Value1);
		List<Card> knifes = Battle.HandZone.Where((Card card) => card is Knife).ToList();
		if (!knifes.NotEmpty())
		{
			yield break;
		}
		if (enemy.IsAlive)
		{
			yield return DebuffAction<KnifeTarget>(enemy);
		}
		yield return new DiscardManyAction(knifes);
		if (enemy.IsAlive)
		{
			KnifeTarget statusEffect = enemy.GetStatusEffect<KnifeTarget>();
			if (statusEffect != null)
			{
				yield return new RemoveStatusEffectAction(statusEffect);
			}
		}
	}
}
