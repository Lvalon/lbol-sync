using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class DanmakuJade : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return new AddCardsToHandAction(Library.CreateCards<PManaCard>(Value1));
		int amount = 0;
		amount += GameRun.SynergyAdditionalCount;
		if (consumingMana.CanAfford(Mana))
		{
			amount++;
		}
		if (amount > 0)
		{
			yield return BuffAction<Firepower>(amount * Value2);
			yield return BuffAction<Spirit>(amount * Value2);
		}
	}
}
