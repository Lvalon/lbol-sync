using LBoL.Core.Cards;

namespace LBoL.Core;

public class CardMovingEventArgs : GameEventArgs
{
	public Card Card { get; internal set; }

	public CardZone SourceZone { get; internal set; }

	public CardZone DestinationZone { get; internal set; }

	protected override string GetBaseDebugString()
	{
		return $"Card = {GameEventArgs.DebugString(Card)}, {SourceZone} -> {DestinationZone}";
	}
}
