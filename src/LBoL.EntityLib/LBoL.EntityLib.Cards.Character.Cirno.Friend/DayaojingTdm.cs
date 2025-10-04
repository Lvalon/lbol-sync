using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno.Friend;

[UsedImplicitly]
public sealed class DayaojingTdm : Card
{
	protected override int AdditionalValue2 => Math.Max(0, Loyalty + UltimateCost);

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
			yield return SkillAnime;
			List<SnowconeTdm> list = Library.CreateCards<SnowconeTdm>(Value1).ToList();
			if (IsUpgraded)
			{
				list.First().Upgrade();
			}
			yield return new AddCardsToHandAction(list);
		}
		else
		{
			int armor = Value2;
			Loyalty += UltimateCost;
			UltimateUsed = true;
			yield return SkillAnime;
			yield return BuffAction<FrostArmor>(armor);
		}
	}
}
