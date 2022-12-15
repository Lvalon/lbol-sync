using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SkyWaterSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardMoved, OnCardMoved);
	}

	private IEnumerable<BattleAction> OnCardMoved(CardMovingEventArgs args)
	{
		if (args.SourceZone == CardZone.Hand && args.DestinationZone == CardZone.Discard && args.Cause == ActionCause.TurnEnd)
		{
			yield return new CastBlockShieldAction(Battle.Player, Level, 0, BlockShieldType.Direct, cast: false);
		}
	}
}
