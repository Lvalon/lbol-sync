using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno.Friend;

[UsedImplicitly]
public sealed class DayaojingFriend : Card
{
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
			yield return PerformAction.Effect(Battle.Player, "DaiyoFairy");
			yield return AttackAction(Battle.RandomAliveEnemy);
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return DefenseAction();
			yield break;
		}
		Loyalty += UltimateCost;
		UltimateUsed = true;
		yield return SkillAnime;
		yield return new AddCardsToHandAction(Library.CreateCards<SummerFlower>(Value1, IsUpgraded));
	}
}
