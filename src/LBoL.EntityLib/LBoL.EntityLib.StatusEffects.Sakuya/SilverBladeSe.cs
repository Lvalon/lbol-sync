using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class SilverBladeSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatisticalTotalDamageDealt, OnOwnerDamageDealt);
	}

	private IEnumerable<BattleAction> OnOwnerDamageDealt(StatisticalDamageEventArgs args)
	{
		if (args.Cause == ActionCause.Card && args.ActionSource is Card { CardType: CardType.Attack })
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, new ShieldInfo(Level), BlockShieldType.Direct, cast: false);
		}
	}
}
