using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class GatherFairy : Card
{
	[UsedImplicitly]
	public int MaxHand => 12;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Battle.MaxHand = MaxHand;
		if (Value2 > 0)
		{
			IEnumerable<Card> randomAutoExileCard = GameRun.GetRandomAutoExileCard(GameRun.BattleCardRng, Value2);
			yield return new AddCardsToHandAction(randomAutoExileCard);
		}
		yield return new DrawManyCardAction(Value1);
	}
}
