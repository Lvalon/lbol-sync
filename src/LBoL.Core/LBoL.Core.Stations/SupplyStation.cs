using System;
using LBoL.Core.Adventures;
using UnityEngine;

namespace LBoL.Core.Stations;

public class SupplyStation : Station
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
}
