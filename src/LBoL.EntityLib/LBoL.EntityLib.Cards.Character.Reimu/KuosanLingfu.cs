using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class KuosanLingfu : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.DamageDealt, OnPlayerDamageDealt);
	}

	private IEnumerable<BattleAction> OnPlayerDamageDealt(DamageEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Cause == ActionCause.Card && args.ActionSource == this)
		{
			DamageInfo damageInfo = args.DamageInfo;
			if (damageInfo.Damage > 0f)
			{
				yield return new CastBlockShieldAction(Battle.Player, 0, (int)damageInfo.Damage, BlockShieldType.Normal, cast: false);
			}
		}
	}
}
