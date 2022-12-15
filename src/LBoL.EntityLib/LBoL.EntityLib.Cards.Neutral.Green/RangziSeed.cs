using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class RangziSeed : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		if (IsUpgraded)
		{
			PManaCard pManaCard = Library.CreateCard<PManaCard>();
			pManaCard.IsReplenish = true;
			list.Add(pManaCard);
		}
		else
		{
			GManaCard gManaCard = Library.CreateCard<GManaCard>();
			gManaCard.IsReplenish = true;
			list.Add(gManaCard);
		}
		yield return new AddCardsToDrawZoneAction(list, DrawZoneTarget.Top);
	}
}
