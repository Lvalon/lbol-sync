using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class SeeFengshuiSe : StatusEffect
{
	[UsedImplicitly]
	public int Block = 5;

	[UsedImplicitly]
	public ScryInfo Scry => new ScryInfo(Level);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
		ReactOwnerEvent(Battle.CardMoved, OnCardMoved);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		NotifyActivating();
		yield return new ScryAction(Scry);
	}

	private IEnumerable<BattleAction> OnCardMoved(CardMovingEventArgs args)
	{
		if (args.ActionSource == this && args.Card.CardType == CardType.Defense)
		{
			yield return new CastBlockShieldAction(Battle.Player, new BlockInfo(Block, BlockShieldType.Direct), cast: false);
		}
	}
}
