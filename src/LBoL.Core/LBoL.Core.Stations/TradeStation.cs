using System;
using LBoL.Core.Adventures;
using LBoL.Core.SaveData;
using UnityEngine;

namespace LBoL.Core.Stations;

public sealed class TradeStation : Station, IAdventureStation
{
	public override StationType Type => StationType.Trade;

	public Adventure Adventure { get; private set; }

	protected internal override void OnEnter()
	{
		Type tradeAdventureType = Stage.TradeAdventureType;
		if ((object)tradeAdventureType == null)
		{
			Debug.LogError("Stage " + Stage.Id + " has no trade adventure");
			return;
		}
		Adventure = Library.CreateAdventure(tradeAdventureType);
		Adventure.SetStation(this);
	}

	public void Restore(Adventure adventure)
	{
		Adventure = adventure;
		Adventure.SetStation(this);
	}

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = Type,
			Adventure = Adventure.Id,
			RewardsReplaceWithMoney = RewardsReplaceWithMoney
		};
	}
}
