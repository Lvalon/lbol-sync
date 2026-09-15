using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.StatusEffects.Neutral.Green;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class YonglinBurst : DisposableCard
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<YonglinBurstSe>(0, 1);
		yield return new DrawManyCardAction(Value1);
		yield return new GainManaAction(Mana);
		yield return new LockRandomTurnManaAction(Value2);
	}
}
