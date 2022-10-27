using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class RedGiantStar : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Overdrive(Value2))
		{
			yield return OverdriveAction(Value2);
			yield return new AddCardsToHandAction(IsUpgraded ? ((ManaCard)Library.CreateCard<PManaCard>()) : ((ManaCard)Library.CreateCard<RManaCard>()));
		}
	}
}
