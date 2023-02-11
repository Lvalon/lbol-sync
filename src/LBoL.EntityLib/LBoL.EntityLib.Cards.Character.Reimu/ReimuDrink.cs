using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Other.Adventure;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuDrink : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return HealAction(Value1);
		if (IsUpgraded)
		{
			yield return BuffAction<TempFirepower>(Value1);
		}
		yield return new AddCardsToHandAction(Library.CreateCards<Xiaozhuo>(Value2));
	}
}
