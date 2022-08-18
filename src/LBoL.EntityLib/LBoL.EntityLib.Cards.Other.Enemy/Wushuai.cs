using System.Collections.Generic;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Other.Enemy;

public sealed class Wushuai : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new ApplyStatusEffectAction<LockedOn>(Battle.Player, Value1, null, null, null, 0f, startAutoDecreasing: false);
			yield return new ExileCardAction(this);
		}
	}
}
