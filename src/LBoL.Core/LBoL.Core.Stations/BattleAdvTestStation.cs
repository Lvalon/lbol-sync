using System;
using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.SaveData;
using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public sealed class BattleAdvTestStation : Station
{
	private EnemyGroupEntry _enemy;

	private Type _adventureType;

	public override StationType Type => StationType.BattleAdvTest;

	public EnemyGroup EnemyGroup { get; private set; }

	public Adventure Adventure { get; private set; }

	public BattleAdvTestStation()
	{
		Status = StationStatus.Unknown;
	}

	public void SetEnemy(EnemyGroupEntry entry)
	{
		if (_enemy != null || _adventureType != null)
		{
			throw new InvalidOperationException("BattleAdvTestStation already has enemy or adventure");
		}
		_enemy = entry;
		EnemyGroup = entry.Generate(GameRun);
	}

	public void SetAdventure(Adventure adventure)
	{
		if (_enemy != null || _adventureType != null)
		{
			throw new InvalidOperationException("BattleAdvTestStation already has enemy or adventure");
		}
		_adventureType = adventure.GetType();
		Adventure = adventure;
		Adventure.SetStation(this);
	}

	public override void Finish()
	{
		if (RewardsReplaceWithMoney.HasValue)
		{
			Rewards.Add(StationReward.CreateMoney(RewardsReplaceWithMoney.Value));
		}
		else
		{
			Card card = null;
			Card card2 = null;
			Card card3 = null;
			Card card4 = null;
			List<Card> list = new List<Card>();
			foreach (var (cardType, cardConfig) in Library.EnumerateCardTypes())
			{
				if (card != null && card2 != null && card3 != null && card4 != null)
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
				else if (card4 == null && cardConfig.Type == CardType.Friend)
				{
					list.Add(card4 = Library.CreateCard(cardType));
				}
			}
			Rewards.Add(StationReward.CreateCards(list));
		}
		base.Finish();
	}

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = Type
		};
	}
}
