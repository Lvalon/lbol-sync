using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Other.Enemy;

namespace LBoL.EntityLib.Cards.Character.Cirno.Friend;

[UsedImplicitly]
public sealed class ClownpieceFriend : Card
{
	[UsedImplicitly]
	public override FriendCostInfo FriendU => new FriendCostInfo(UltimateCost, FriendCostType.Active);

	[UsedImplicitly]
	public ManaGroup StartMana => ManaGroup.Philosophies(3);

	public override IEnumerable<BattleAction> OnTurnStartedInHand()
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
		for (int i = 0; i < Battle.FriendPassiveTimes; i++)
		{
			if (Battle.BattleShouldEnd)
			{
				break;
			}
			yield return PerformAction.Sfx("FairySupport");
			yield return BuffAction<TempFirepower>(Value2);
		}
	}

	protected override IEnumerable<BattleAction> SummonActions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(StartMana);
		foreach (BattleAction item in base.SummonActions(selector, consumingMana, precondition))
		{
			yield return item;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return SkillAnime;
			yield return new DrawManyCardAction(Value1);
			if (!IsUpgraded)
			{
				yield return new AddCardsToDiscardAction(Library.CreateCard<Lunatic>());
			}
		}
		else
		{
			Loyalty += UltimateCost;
			yield return SkillAnime;
			yield return new GainManaAction(Mana);
			yield return new AddCardsToDiscardAction(Library.CreateCard<Lunatic>());
		}
	}
}
