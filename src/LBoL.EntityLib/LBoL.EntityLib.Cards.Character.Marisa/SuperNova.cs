using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class SuperNova : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		if (Battle.HandZone.Count >= Battle.MaxHand || Battle.DrawZone.Count <= 0)
		{
			yield break;
		}
		List<Card> list = Battle.DrawZone.Where((Card card) => card.CardType == CardType.Attack).SampleManyOrAll(Value1, BattleRng).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in list)
		{
			if (Battle.HandZone.Count == Battle.MaxHand)
			{
				break;
			}
			yield return new MoveCardAction(item, CardZone.Hand);
		}
	}
}
