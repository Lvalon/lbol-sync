using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class SunhuaiHufu : Exhibit
{
	protected override string GetBaseDescription()
	{
		if (GameRun == null || !GameRun.Player.Exhibits.Contains(this))
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(PlayerUnit player)
	{
		RefreshCounter();
		HandleGameRunEvent(GameRun.DeckCardsAdded, (CardsEventArgs _) =>
		{
			RefreshCounter();
		});
		HandleGameRunEvent(GameRun.DeckCardsRemoved, (CardsEventArgs _) =>
		{
			RefreshCounter();
		});
	}

	private void RefreshCounter()
	{
		if (GameRun != null)
		{
			Counter = GameRun.BaseDeck.Count((Card card) => card.CardType == CardType.Misfortune);
		}
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			Blackout = true;
		});
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Counter > 0)
		{
			int level = Counter * Value1;
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Firepower>(Owner, level);
			yield return new ApplyStatusEffectAction<Spirit>(Owner, level);
		}
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
