using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiUltimate : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (!Battle.BattleShouldEnd)
		{
			Card card = Battle.DrawZone.FirstOrDefault();
			if (card != null)
			{
				yield return new PlayCardAction(card);
			}
			yield return BuffAction<KoishiUltimateSe>(1);
		}
	}
}
