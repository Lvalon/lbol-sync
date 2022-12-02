using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Neutral.NoColor;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class Jubin : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		foreach (EnemyUnit alife in Battle.EnemyGroup.Alives)
		{
			if (alife.HasStatusEffect<Cold>())
			{
				yield return new RemoveStatusEffectAction(alife.GetStatusEffect<Cold>());
				yield return new AddCardsToHandAction(Library.CreateCard<UManaCard>());
			}
		}
	}
}
