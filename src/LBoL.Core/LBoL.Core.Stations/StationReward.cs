using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Stations;

public class StationReward
{
	public StationRewardType Type { get; private set; }

	public int Money { get; private set; }

	public Exhibit Exhibit { get; private set; }

	public List<Card> Cards { get; private set; }

	public static StationReward CreateMoney(int money)
	{
		return new StationReward
		{
			Type = StationRewardType.Money,
			Money = money
		};
	}

	public static StationReward CreateExhibit(Exhibit exhibit)
	{
		return new StationReward
		{
			Type = StationRewardType.Exhibit,
			Exhibit = exhibit
		};
	}

	public static StationReward CreateCards(IEnumerable<Card> cards)
	{
		return new StationReward
		{
			Type = StationRewardType.Card,
			Cards = cards.ToList()
		};
	}

	public static StationReward CreateCards(params Card[] cards)
	{
		return new StationReward
		{
			Type = StationRewardType.Card,
			Cards = cards.ToList()
		};
	}

	public static StationReward CreateToolCard(Card card)
	{
		List<Card> cards = new List<Card> { card };
		return new StationReward
		{
			Type = StationRewardType.Tool,
			Cards = cards
		};
	}

	public static StationReward CreateRemoveCard()
	{
		return new StationReward
		{
			Type = StationRewardType.RemoveCard
		};
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Type).Append(": ");
		switch (Type)
		{
		case StationRewardType.Money:
			stringBuilder.Append(Money);
			break;
		case StationRewardType.Card:
			stringBuilder.Append(", ".Join(Cards.Select((Card card) => card.Name)));
			break;
		case StationRewardType.Exhibit:
			stringBuilder.Append(Exhibit.Name);
			break;
		case StationRewardType.Tool:
			stringBuilder.Append(", ".Join(Cards.Select((Card card) => card.Name)));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case StationRewardType.RemoveCard:
			break;
		}
		return stringBuilder.ToString();
	}
}
