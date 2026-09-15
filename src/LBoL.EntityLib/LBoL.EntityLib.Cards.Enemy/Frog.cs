using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Enemy;

public sealed class Frog : Card
{
	[UsedImplicitly]
	public string CardName
	{
		get
		{
			if (OriginalCard == null)
			{
				return "Game.UnknownCard".Localize();
			}
			return OriginalCard.Name;
		}
	}

	public Card OriginalCard { get; set; }

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card originalCard = OriginalCard;
		if (originalCard != null && originalCard.Battle == null)
		{
			yield return new AddCardsToHandAction(new List<Card> { OriginalCard }, AddCardsType.Normal, dontSetInstanceId: true);
		}
	}

	public override IEnumerable<BattleAction> AfterUseAction()
	{
		yield return new RemoveCardAction(this);
	}

	public override IEnumerable<BattleAction> AfterFollowPlayAction()
	{
		yield return new RemoveCardAction(this);
	}

	public override IEnumerable<Card> EnumerateRelativeCards()
	{
		if (OriginalCard != null)
		{
			yield return OriginalCard;
		}
	}
}
