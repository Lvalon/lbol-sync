using LBoL.Core.Cards;

namespace LBoL.Core;

public class CardEventArgs : GameEventArgs
{
	public Card Card { get; set; }

	protected override string GetBaseDebugString()
	{
		return "Card = " + GameEventArgs.DebugString(Card);
	}
}
