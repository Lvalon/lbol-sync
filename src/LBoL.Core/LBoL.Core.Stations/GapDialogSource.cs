namespace LBoL.Core.Stations;

public class GapDialogSource
{
	public string DialogName { get; }

	public object CommandHandler { get; }

	public GapDialogSource(string dialogName, object commandHandler)
	{
		DialogName = dialogName;
		CommandHandler = commandHandler;
	}
}
