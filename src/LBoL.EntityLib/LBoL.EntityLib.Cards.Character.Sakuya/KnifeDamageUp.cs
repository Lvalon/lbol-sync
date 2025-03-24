using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class KnifeDamageUp : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<KnifeDamageUpSe>(Value1);
		yield return new AddCardsToHandAction(Library.CreateCards<Knife>(Value2));
	}
}
