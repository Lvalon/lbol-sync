using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuHuashan : Card
{
	public override void Initialize()
	{
		base.Initialize();
		if (Config.Type == CardType.Tool)
		{
			throw new InvalidOperationException("Deck counter enabled card 'ReimuHuashan' must not be Tool.");
		}
		DeckCounter = 0;
	}

	protected override string GetBaseDescription()
	{
		if (DeckCounter != 0)
		{
			return GetExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	public override IEnumerable<BattleAction> AfterUseAction()
	{
		DeckCounter = 1;
		Card deckCardByInstanceId = Battle.GameRun.GetDeckCardByInstanceId(InstanceId);
		if (deckCardByInstanceId != null)
		{
			deckCardByInstanceId.DeckCounter = DeckCounter;
		}
		return base.AfterUseAction();
	}

	public override IEnumerable<BattleAction> AfterFollowPlayAction()
	{
		DeckCounter = 1;
		Card deckCardByInstanceId = Battle.GameRun.GetDeckCardByInstanceId(InstanceId);
		if (deckCardByInstanceId != null)
		{
			deckCardByInstanceId.DeckCounter = DeckCounter;
		}
		return base.AfterFollowPlayAction();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Battle.ReimuHuashanTimes <= 0 && this == Battle.EnumerateAllCards().FirstOrDefault((Card card) => card is ReimuHuashan && card.DeckCounter == 1))
		{
			yield return new ExileCardAction(this);
			yield return BuffAction<Firepower>(Value1);
			BattleController battle = Battle;
			int reimuHuashanTimes = battle.ReimuHuashanTimes + 1;
			battle.ReimuHuashanTimes = reimuHuashanTimes;
			DeckCounter = 0;
			Card deckCardByInstanceId = Battle.GameRun.GetDeckCardByInstanceId(InstanceId);
			if (deckCardByInstanceId != null)
			{
				deckCardByInstanceId.DeckCounter = DeckCounter;
			}
		}
	}
}
