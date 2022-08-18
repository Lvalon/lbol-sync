namespace LBoL.Presentation.Bullet;

public class BulletEvent
{
	public int EventStart { get; }

	public int EventDuration { get; }

	public float[][] EventNumber { get; }

	public float RuntimeEventNumber { get; set; }

	public int[] EventType { get; }

	public bool EvSetup { get; set; }

	public float EvTimer { get; set; }

	public float Delta { get; set; }

	public BulletEvent(int eventStart, int eventDuration, float[][] eventNumber, int[] eventType)
	{
		EventStart = eventStart;
		EventDuration = eventDuration;
		EventNumber = eventNumber;
		EventType = eventType;
	}
}
