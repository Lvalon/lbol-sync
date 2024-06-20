using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class ColdBreath : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		bool cold = false;
		if (selector.SelectedEnemy.HasStatusEffect<Cold>())
		{
			cold = true;
		}
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd && cold)
		{
			yield return new GainManaAction(Mana);
		}
	}
}
