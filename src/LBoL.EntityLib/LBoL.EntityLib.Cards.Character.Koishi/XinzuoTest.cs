using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Neutral.NoColor;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class XinzuoTest : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new AddCardsToHandAction(Library.CreateCards<Astrology>(Value1));
		if (!PlayInTriggered)
		{
			yield break;
		}
		foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
		{
			yield return new ApplyStatusEffectAction<Starfall>(allAliveEnemy, Value2);
		}
	}
}
