using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;

namespace LBoL.Core.Cards;

[UsedImplicitly]
public sealed class Xiaozhuo : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<TempFirepower>(Value1);
	}
}
