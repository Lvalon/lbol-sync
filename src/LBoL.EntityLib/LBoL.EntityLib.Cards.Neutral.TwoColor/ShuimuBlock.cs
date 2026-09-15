using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class ShuimuBlock : Card
{
	protected override int AdditionalBlock => DeckCounter.Value;

	public override void Initialize()
	{
		base.Initialize();
		if (Config.Type == CardType.Tool)
		{
			throw new InvalidOperationException("Deck counter enabled card 'ShuimuBlock' must not be Tool.");
		}
		DeckCounter = 0;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
	}

	public override IEnumerable<BattleAction> AfterUseAction()
	{
		DeckCounter += Value1;
		Card deckCardByInstanceId = Battle.GameRun.GetDeckCardByInstanceId(InstanceId);
		if (deckCardByInstanceId != null)
		{
			deckCardByInstanceId.DeckCounter = DeckCounter;
		}
		return base.AfterUseAction();
	}

	public override IEnumerable<BattleAction> AfterFollowPlayAction()
	{
		DeckCounter += Value1;
		Card deckCardByInstanceId = Battle.GameRun.GetDeckCardByInstanceId(InstanceId);
		if (deckCardByInstanceId != null)
		{
			deckCardByInstanceId.DeckCounter = DeckCounter;
		}
		return base.AfterFollowPlayAction();
	}
}
