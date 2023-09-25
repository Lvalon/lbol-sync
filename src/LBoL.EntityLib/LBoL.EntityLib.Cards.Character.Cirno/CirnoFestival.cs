using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CirnoFestival : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Graze>(Value1);
		List<Card> list = Battle.HandZone.Where((Card card) => !card.IsForbidden && card.Cost.Amount > 0).ToList();
		if (list.Count > 0)
		{
			Card[] array = list.SampleManyOrAll(Value2, BattleRng);
			foreach (Card obj in array)
			{
				obj.DecreaseTurnCost(ManaGroup.FromComponents(obj.Cost.EnumerateComponents().SampleManyOrAll(1, BattleRng)));
				obj.NotifyActivating();
			}
		}
	}
}
