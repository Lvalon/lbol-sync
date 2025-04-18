using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class PrivateSquare : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Count = Limit;
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.CardPlayed, OnCardPlayed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.BattleShouldEnd && Battle.Player.IsInTurn)
		{
			yield break;
		}
		if (args.Card is SakuyaLock)
		{
			NotifyActivating();
			string gunName = ((Level >= 15) ? "ESakuyaSE1" : "ESakuyaSE");
			DamageAction da = new DamageAction(Owner, Battle.Player, DamageInfo.Attack(Level), gunName);
			yield return da;
			yield return new StatisticalTotalDamageAction(new DamageAction[1] { da });
		}
		else if (Count > 1)
		{
			int count = Count - 1;
			Count = count;
			if (Count == 1)
			{
				Highlight = true;
			}
		}
		else
		{
			Highlight = false;
			Count = Limit;
			NotifyActivating();
			string gunName2 = ((Level >= 15) ? "ESakuyaSE1" : "ESakuyaSE");
			DamageAction da = new DamageAction(Owner, Battle.Player, DamageInfo.Attack(Level), gunName2);
			yield return da;
			yield return new StatisticalTotalDamageAction(new DamageAction[1] { da });
		}
	}

	private IEnumerable<BattleAction> OnCardPlayed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Card is SakuyaLock)
		{
			NotifyActivating();
			string gunName = ((Level >= 15) ? "ESakuyaSE1" : "ESakuyaSE");
			DamageAction da = new DamageAction(Owner, Battle.Player, DamageInfo.Attack(Level), gunName);
			yield return da;
			yield return new StatisticalTotalDamageAction(new DamageAction[1] { da });
		}
	}
}
