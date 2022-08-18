using LBoL.Base;
using LBoL.Core.Cards;

namespace LBoL.Core;

public class CardUsingEventArgs : GameEventArgs
{
	public Card Card { get; set; }

	public UnitSelector Selector { get; set; }

	public ManaGroup ConsumingMana { get; set; }

	protected override string GetBaseDebugString()
	{
		return GameEventArgs.DebugString(Card) + " -> {" + GameEventArgs.DebugString(Selector) + "}";
	}
}
