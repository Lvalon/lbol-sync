using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToHandAction : EventBattleAction<CardsEventArgs>
{
	public AddCardsType PresentationType { get; }

	public bool DontSetInstanceId { get; }

	public AddCardsToHandAction(params Card[] cards)
		: this(cards, AddCardsType.Normal, false)
	{
	}

	public AddCardsToHandAction(IEnumerable<Card> cards, AddCardsType presentationType = AddCardsType.Normal, bool dontSetInstanceId = false)
	{
		Args = new CardsEventArgs
		{
			Cards = cards.ToArray()
		};
		PresentationType = presentationType;
		DontSetInstanceId = dontSetInstanceId;
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		while (Battle.HandZone.Count((Card card) => card.IsAutoExile) > 0 && Battle.HandZone.Count + Args.Cards.Length - Battle.MaxHand > 0)
		{
			List<Card> autoExiles = Battle.HandZone.Where((Card card) => card.IsAutoExile).ToList();
			int count = Battle.HandZone.Count + Args.Cards.Length - Battle.MaxHand;
			if (autoExiles.Count > 0 && count > 0)
			{
				yield return CreatePhase("AutoExile", () =>
				{
					Battle.React(new ExileManyCardAction(autoExiles.GetRange(0, Math.Min(autoExiles.Count, count))), Args.Cards.First(), ActionCause.AutoExile);
				});
			}
		}
		yield return CreatePhase("PreEvent", () =>
		{
			Battle.CardsAddingToHand.Execute(Args);
		});
		yield return CreatePhase("Main", () =>
		{
			List<Card> list = new List<Card>();
			Card[] cards = Args.Cards;
			foreach (Card card in cards)
			{
				if (Battle.AddCardToHand(card, DontSetInstanceId) == CancelCause.None)
				{
					list.Add(card);
				}
			}
			if (!list.SequenceEqual(Args.Cards))
			{
				Args.Cards = list.ToArray();
				Args.IsModified = true;
			}
			Args.CanCancel = false;
		}, hasViewer: true);
		yield return CreatePhase("PostEvent", () =>
		{
			Battle.CardsAddedToHand.Execute(Args);
		});
	}
}
