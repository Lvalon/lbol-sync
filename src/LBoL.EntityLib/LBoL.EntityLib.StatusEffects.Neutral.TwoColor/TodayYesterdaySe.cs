using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class TodayYesterdaySe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.DamageReceived, OnPlayerDamageReceived);
	}

	private IEnumerable<BattleAction> OnPlayerDamageReceived(DamageEventArgs args)
	{
		if (args.DamageInfo.IsGrazed)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Level);
		}
	}
}
