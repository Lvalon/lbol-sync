using System;
using LBoL.Core.Adventures;

namespace LBoL.Core.Stations;

public class EntryStation : Station
{
	public override StationType Type => StationType.Entry;

	public Adventure DebutAdventure
	{
		get
		{
			Type debutAdventureType = Stage.DebutAdventureType;
			if ((object)debutAdventureType == null)
			{
				return null;
			}
			Adventure adventure = Library.CreateAdventure(debutAdventureType);
			adventure.SetStation(this);
			return adventure;
		}
	}
}
