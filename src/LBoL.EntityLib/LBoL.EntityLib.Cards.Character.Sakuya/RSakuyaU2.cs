using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class RSakuyaU2 : Card
{
	private bool trigger;

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string ExtraDescription1 { get; set; }

	protected override string GetBaseDescription()
	{
		if (!trigger)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	public override IEnumerable<BattleAction> OnDraw()
	{
		List<Card> list = Battle.HandZone.Where((Card c) => c != this).ToList();
		if (list.Count > 0)
		{
			SelectCardInteraction selectOtherHandsInteraction = new SelectCardInteraction(1, 1, list)
			{
				Source = this
			};
			yield return new InteractionAction(selectOtherHandsInteraction);
			if (IsUpgraded)
			{
				yield return new ExileCardAction(selectOtherHandsInteraction.SelectedCards.First());
			}
			else
			{
				yield return new DiscardAction(selectOtherHandsInteraction.SelectedCards.First());
			}
		}
		List<Card> list2 = Battle.HandZone.Where((Card c) => c != this).ToList();
		if (list2.Count > 0)
		{
			trigger = true;
			NotifyChanged();
			SelectCardInteraction selectHandsToDupInteraction = new SelectCardInteraction(1, 1, list2)
			{
				Source = this
			};
			yield return new InteractionAction(selectHandsToDupInteraction);
			yield return new AddCardsToHandAction(1.Times((int _) => selectHandsToDupInteraction.SelectedCards.First().CloneBattleCard()));
			trigger = false;
			NotifyChanged();
		}
	}
}
