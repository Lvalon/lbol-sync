using LBoL.Core.Cards;

namespace LBoL.Core;

public class CardMovingToDrawZoneEventArgs : GameEventArgs
{
	public Card Card { get; internal set; }

	public CardZone SourceZone { get; internal set; }

	public DrawZoneTarget DrawZoneTarget { get; internal set; }

	protected override string GetBaseDebugString()
	{
		return $"Card = {GameEventArgs.DebugString(Card)}, {SourceZone} -> {DrawZoneTarget}";
	}
}
