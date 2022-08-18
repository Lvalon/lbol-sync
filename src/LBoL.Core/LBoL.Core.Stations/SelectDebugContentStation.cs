using System;
using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public class SelectDebugContentStation : Station
{
	private EnemyGroupEntry _enemy;

	private Type _adventureType;

	public EnemyGroup EnemyGroup { get; private set; }

	public Adventure Adventure { get; private set; }

	public override StationType Type => StationType.BattleAdvTest;

	public SelectDebugContentStation()
	{
		Status = StationStatus.Unknown;
	}

	public void SetEnemy(EnemyGroupEntry entry)
	{
		if (_enemy != null || _adventureType != null)
		{
			throw new InvalidOperationException("SelectDebugContentStation already has enemy or adventure");
		}
		_enemy = entry;
		EnemyGroup = entry.Generate(GameRun);
	}

	public void SetAdventure(Type type)
	{
		if (_enemy != null || _adventureType != null)
		{
			throw new InvalidOperationException("SelectDebugContentStation already has enemy or adventure");
		}
		_adventureType = type;
		Adventure = Library.CreateAdventure(type);
		Adventure.SetStation(this);
	}

	public override void Finish()
	{
		Card card = null;
		Card card2 = null;
		Card card3 = null;
		List<Card> list = new List<Card>();
		foreach (var (cardType, cardConfig) in Library.EnumerateCardTypes())
		{
			if (card != null && card2 != null && card3 != null)
			{
				break;
			}
			if (card == null && cardConfig.IsXCost)
			{
				list.Add(card = Library.CreateCard(cardType));
			}
			else if (card2 == null && cardConfig.Type == CardType.Tool)
			{
				list.Add(card2 = Library.CreateCard(cardType));
			}
			else if (card3 == null && cardConfig.Type == CardType.Ability)
			{
				list.Add(card3 = Library.CreateCard(cardType));
			}
		}
		Rewards.Add(StationReward.CreateCards(list));
		base.Finish();
	}
}
