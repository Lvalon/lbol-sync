using System;
using LBoL.Core.Adventures;
using LBoL.Core.SaveData;
using UnityEngine;

namespace LBoL.Core.Stations;

public sealed class SupplyStation : Station, IAdventureStation
{
	public override StationType Type => StationType.Supply;

	public Adventure Adventure { get; private set; }

	protected internal override void OnEnter()
	{
		Type supplyAdventureType = Stage.SupplyAdventureType;
		if ((object)supplyAdventureType == null)
		{
			Debug.LogError("Stage " + Stage.Id + " has no supply adventure");
			return;
		}
		Adventure = Library.CreateAdventure(supplyAdventureType);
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
			Type = StationType.Supply,
			Adventure = Adventure.GetType().Name,
			RewardsReplaceWithMoney = RewardsReplaceWithMoney
		};
	}
}
