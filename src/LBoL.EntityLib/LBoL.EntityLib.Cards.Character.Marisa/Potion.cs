using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Marisa;

public sealed class Potion : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new GainManaAction(Mana);
			EnemyUnit enemyUnit = Battle.EnemyGroup.Where((EnemyUnit u) => u.IsAlive).Sample(GameRun.BattleRng);
			if (enemyUnit != null && enemyUnit.IsAlive)
			{
				yield return AttackAction(enemyUnit);
			}
			yield return new ExileCardAction(this);
		}
	}
}
