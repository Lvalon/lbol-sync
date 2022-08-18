using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class PrivateSquare : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Count = Limit;
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Battle.Player.IsInTurn)
		{
			if (args.Card is SakuyaLock)
			{
				NotifyActivating();
				string gunName = ((Level >= 15) ? "ESakuyaSE1" : "ESakuyaSE");
				yield return new DamageAction(Owner, Battle.Player, DamageInfo.Attack(Level), gunName);
			}
			else if (Count > 1)
			{
				int count = Count - 1;
				Count = count;
			}
			else
			{
				Count = Limit;
				NotifyActivating();
				string gunName2 = ((Level >= 15) ? "ESakuyaSE1" : "ESakuyaSE");
				yield return new DamageAction(Owner, Battle.Player, DamageInfo.Attack(Level), gunName2);
			}
		}
	}
}
