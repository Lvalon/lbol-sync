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
			string gunName = "地狱雨";
			if (Count > 10)
			{
				gunName = "地狱雨B";
			}
			if (Count > 20)
			{
				gunName = "地狱雨C";
			}
			yield return new DamageAction(Battle.Player, Battle.EnemyGroup.Alives, DamageInfo.Reaction(Count), gunName);
			Count = 0;
		}
	}
}
