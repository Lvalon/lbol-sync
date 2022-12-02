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
		if (IsUpgraded)
		{
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<PManaCard>(1), DrawZoneTarget.Top);
		}
		else
		{
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<GManaCard>(1), DrawZoneTarget.Top);
		}
	}
}
