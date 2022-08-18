using System;
using LBoL.Core.Adventures;
using UnityEngine;

namespace LBoL.Core.Stations;

public class TradeStation : Station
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
}
