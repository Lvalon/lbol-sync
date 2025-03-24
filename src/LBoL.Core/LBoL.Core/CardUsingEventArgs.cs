using LBoL.Base;
using LBoL.Core.Cards;

namespace LBoL.Core;

public class CardUsingEventArgs : GameEventArgs
{
	public Card Card { get; internal set; }

	public UnitSelector Selector { get; internal set; }

	public ManaGroup ConsumingMana { get; internal set; }

	public bool PlayTwice { get; set; }

	public bool Kicker { get; set; }

	public CardUsingEventArgs Clone()
	{
		return new CardUsingEventArgs
		{
			Card = Card,
			Selector = Selector,
			ConsumingMana = ConsumingMana,
			PlayTwice = PlayTwice,
			Kicker = Kicker
		};
	}

	protected override string GetBaseDebugString()
	{
		return GameEventArgs.DebugString(Card) + " -> {" + GameEventArgs.DebugString(Selector) + "}";
	}
}
