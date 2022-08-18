using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.Black;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class ShibaiChanwu : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (IsUpgraded)
		{
			List<Card> list = new List<Card>();
			list.AddRange(Library.CreateCards<Potion>(Value1));
			list.AddRange(Library.CreateCards<Shadow>(Value2));
			yield return new AddCardsToDiscardAction(list);
		}
		else
		{
			yield return new AddCardsToDiscardAction(Library.CreateCards<Potion>(Value1));
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<Shadow>(Value2), DrawZoneTarget.Random);
		}
	}
}
