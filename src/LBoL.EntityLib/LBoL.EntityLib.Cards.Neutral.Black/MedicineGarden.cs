using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class MedicineGarden : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Unit[] units = selector.GetUnits(Battle);
		foreach (Unit target in units)
		{
			yield return new HealAction(Battle.Player, target, Value1);
		}
		foreach (BattleAction item in DebuffAction<Poison>(selector.GetUnits(Battle), Value1))
		{
			yield return item;
		}
	}
}
