using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class FangxiangAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (selector.SelectedEnemy.HasStatusEffect<Poison>())
		{
			CardGuns = new Guns(GunName, Value2);
			foreach (GunPair gunPair in CardGuns.GunPairs)
			{
				yield return AttackAction(selector, gunPair);
			}
		}
		else
		{
			yield return DebuffAction<Poison>(selector.SelectedEnemy, Value1);
		}
	}
}
