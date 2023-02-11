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
	private int _discardCount;

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.CardMoved, OnCardMoved);
		ReactOwnerEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private void OnCardMoved(CardMovingEventArgs args)
	{
		if (args.SourceZone == CardZone.Hand && args.DestinationZone == CardZone.Discard && args.Cause == ActionCause.TurnEnd)
		{
			_discardCount++;
		}
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		if (_discardCount > 0)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, _discardCount * Level, 0, BlockShieldType.Direct, cast: false);
			_discardCount = 0;
		}
	}
}
