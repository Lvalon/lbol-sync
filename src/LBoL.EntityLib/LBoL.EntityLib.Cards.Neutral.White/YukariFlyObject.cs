using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Neutral.White;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class YukariFlyObject : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<YukariFlyObjectSe>(Value1);
	}
}
