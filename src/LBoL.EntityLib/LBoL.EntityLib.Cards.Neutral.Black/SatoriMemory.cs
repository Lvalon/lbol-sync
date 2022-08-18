using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class SatoriMemory : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IEnumerable<Card> source = Battle.DiscardZone.Where((Card card2) => card2.CardType == CardType.Attack);
		Card[] cards = source.SampleManyOrAll(Value1, GameRun.BattleRng);
		Card[] array = cards;
		foreach (Card card in array)
		{
			yield return new MoveCardAction(card, CardZone.Hand);
		}
		if (PlayInTriggered)
		{
			Card[] array2 = cards;
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				array2[num2].DecreaseTurnCost(ManaGroup.Anys(1));
			}
		}
	}
}
