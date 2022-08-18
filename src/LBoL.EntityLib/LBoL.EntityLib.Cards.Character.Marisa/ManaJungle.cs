using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class ManaJungle : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		yield return new AddCardsToHandAction(Library.CreateCards<PManaCard>(Value1));
		yield return new ExileCardAction(this);
	}
}
