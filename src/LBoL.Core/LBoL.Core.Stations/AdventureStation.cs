using LBoL.Core.Adventures;
using LBoL.Core.SaveData;

namespace LBoL.Core.Stations;

public sealed class AdventureStation : Station
{
	public override StationType Type => StationType.Adventure;

	public Adventure Adventure { get; private set; }

	protected internal override void OnEnter()
	{
		Adventure = Library.CreateAdventure(Stage.GetAdventure());
		Adventure.SetStation(this);
	}

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = Type,
			Adventure = Adventure.GetType().Name
		};
	}
}
