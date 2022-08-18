using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class YinglangHowl : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		foreach (BattleAction item in DebuffAction<TempFirepowerNegative>(selector.GetUnits(Battle), Value1))
		{
			yield return item;
		}
		foreach (BattleAction item2 in DebuffAction<Vulnerable>(selector.GetUnits(Battle), 0, Value2))
		{
			yield return item2;
		}
	}
}
