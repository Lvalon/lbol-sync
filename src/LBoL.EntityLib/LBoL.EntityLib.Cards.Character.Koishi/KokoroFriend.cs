using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KokoroFriend : Card
{
	[UsedImplicitly]
	public override FriendCostInfo FriendU => new FriendCostInfo(UltimateCost, FriendCostType.Active);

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
		for (int i = 0; i < Battle.FriendPassiveTimes; i++)
		{
			if (Battle.BattleShouldEnd)
			{
				yield break;
			}
			yield return PerformAction.Sfx("FairySupport");
			yield return new DreamCardsAction(Value1);
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return SkillAnime;
			yield return BuffAction<MoodPassion>();
		}
		else if (((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active2)
		{
			Loyalty += ActiveCost2;
			yield return SkillAnime;
			yield return BuffAction<MoodPeace>();
		}
		else
		{
			Loyalty += UltimateCost;
			yield return SkillAnime;
			yield return BuffAction<MoodEpiphany>();
		}
	}
}
