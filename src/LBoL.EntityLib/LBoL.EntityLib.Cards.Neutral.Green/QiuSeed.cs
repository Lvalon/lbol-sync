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
public sealed class QiuSeed : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IEnumerable<GManaCard> enumerable = Library.CreateCards<GManaCard>(1, IsUpgraded);
		foreach (GManaCard item in enumerable)
		{
			item.IsReplenish = true;
		}
		yield return new AddCardsToDrawZoneAction(enumerable, DrawZoneTarget.Top);
	}
}
