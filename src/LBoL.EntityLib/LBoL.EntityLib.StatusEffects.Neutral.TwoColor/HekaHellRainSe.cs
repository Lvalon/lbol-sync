using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class HekaHellRainSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		SetCount();
		HandleOwnerEvent(Battle.CardUsed, (CardUsingEventArgs _) =>
		{
			SetCount();
		});
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private void SetCount()
	{
		Count = Battle.TurnCardUsageHistory.Count * Level;
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (Count > 0)
		{
			NotifyActivating();
			yield return new DamageAction(Battle.Player, Battle.EnemyGroup.Alives, DamageInfo.Reaction(Count));
			Count = 0;
		}
	}
}
