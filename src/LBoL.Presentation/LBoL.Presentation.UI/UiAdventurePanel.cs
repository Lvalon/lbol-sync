using LBoL.Core.Adventures;

namespace LBoL.Presentation.UI;

public abstract class UiAdventurePanel<TAdventure> : UiPanel, IAdventureHandler where TAdventure : Adventure
{
	public TAdventure Adventure { get; private set; }

	public void EnterAdventure(Adventure adventure)
	{
		Adventure = (TAdventure)adventure;
	}

	public void LeaveAdventure(Adventure adventure)
	{
		Adventure = null;
	}
}
