using LBoL.Core.Adventures;

namespace LBoL.Core.Stations;

public class AdventureStation : Station
{
	public override StationType Type => StationType.Adventure;

	public Adventure Adventure { get; private set; }

	protected internal override void OnEnter()
	{
		Adventure = Library.CreateAdventure(Stage.GetAdventure());
		Adventure.SetStation(this);
	}
}
