using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class CSakuyaUU2 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		if (!Battle.HandZone.Empty())
		{
			yield return new DiscardSelectedHandsAction(Value2, Value2);
		}
		for (int i = 0; i < Value2; i++)
		{
			yield return new AddCardsToHandAction(Library.CreateCard<Knife>(IsUpgraded));
		}
	}
}
