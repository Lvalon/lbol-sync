using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class KoishiUltimateSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		if (Battle.DrawZone.Count <= 0)
		{
			yield break;
		}
		NotifyActivating();
		int level = Level;
		for (int i = 0; i < level; i++)
		{
			if (Battle.BattleShouldEnd)
			{
				break;
			}
			Card card = Battle.DrawZone.FirstOrDefault();
			if (card != null)
			{
				yield return new PlayCardAction(card);
			}
		}
	}
}
