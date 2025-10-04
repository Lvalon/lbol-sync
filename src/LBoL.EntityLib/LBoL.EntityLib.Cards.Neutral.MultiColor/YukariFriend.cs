using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Neutral.MultiColor;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class YukariFriend : Card
{
	[UsedImplicitly]
	public int Fire
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.TurnCardUsageHistory.Count((Card c) => c.CardType == CardType.Defense);
		}
	}

	public override IEnumerable<BattleAction> OnTurnEndingInHand()
	{
		return GetPassiveActions();
	}

	public override IEnumerable<BattleAction> GetPassiveActions()
	{
		if (!Summoned || Battle.BattleShouldEnd)
		{
			yield break;
		}
		NotifyActivating();
		Loyalty += PassiveCost;
		if (Fire > 0)
		{
			for (int i = 0; i < Battle.FriendPassiveTimes; i++)
			{
				if (Battle.BattleShouldEnd)
				{
					yield break;
				}
				yield return BuffAction<Firepower>(Fire);
			}
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return SkillAnime;
			if (Battle.ExileZone.Count > 0)
			{
				SelectCardInteraction interaction = new SelectCardInteraction(1, 1, Battle.ExileZone)
				{
					Source = this
				};
				yield return new InteractionAction(interaction);
				Card card = interaction.SelectedCards.FirstOrDefault();
				if (card != null)
				{
					yield return new MoveCardAction(card, CardZone.Hand);
				}
			}
		}
		else
		{
			Loyalty += UltimateCost;
			UltimateUsed = true;
			if (!Battle.BattleShouldEnd)
			{
				yield return BuffAction<YukariFriendSe>(1);
			}
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.CardUsed, (CardUsingEventArgs _) =>
		{
			if (Zone == CardZone.Hand)
			{
				NotifyChanged();
			}
		});
	}
}
