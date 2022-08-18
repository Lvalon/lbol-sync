using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class Panzi : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		Card card = CloneBattleCard();
		yield return new AddCardsToHandAction(card);
	}
}
