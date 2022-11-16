using System;
using LBoL.Core.Adventures;
using LBoL.Core.SaveData;

namespace LBoL.Core.Stations;

public sealed class EntryStation : Station, IAdventureStation
{
	private Adventure _adventure;

	public override StationType Type => StationType.Entry;

	public Adventure DebutAdventure
	{
		get
		{
			if (_adventure != null)
			{
				return _adventure;
			}
			Type debutAdventureType = Stage.DebutAdventureType;
			if ((object)debutAdventureType == null)
			{
				return null;
			}
			_adventure = Library.CreateAdventure(debutAdventureType);
			_adventure.SetStation(this);
			return _adventure;
		}
	}

	Adventure IAdventureStation.Adventure => DebutAdventure;

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = Type
		};
	}
}
