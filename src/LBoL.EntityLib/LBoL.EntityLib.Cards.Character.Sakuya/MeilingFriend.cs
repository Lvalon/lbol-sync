using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class MeilingFriend : Card
{
	public int Graze
	{
		get
		{
			if (!IsUpgraded)
			{
				return 1;
			}
			return 2;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.StatisticalTotalDamageReceived, OnStatisticalTotalDamageReceived);
	}

	private IEnumerable<BattleAction> OnStatisticalTotalDamageReceived(StatisticalDamageEventArgs args)
	{
		if (Zone == CardZone.Hand && Summoned && !Battle.BattleShouldEnd)
		{
			return GetPassiveActions();
		}
		return null;
	}

	public override IEnumerable<BattleAction> GetPassiveActions()
	{
		NotifyActivating();
		Loyalty += PassiveCost;
		for (int i = 0; i < Battle.FriendPassiveTimes; i++)
		{
			if (Battle.BattleShouldEnd)
			{
				break;
			}
			yield return PerformAction.Sfx("FairySupport");
			yield return new AddCardsToHandAction(Library.CreateCard<Knife>());
		}
	}

	protected override IEnumerable<BattleAction> SummonActions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Graze>(Graze);
		foreach (BattleAction item in base.SummonActions(selector, consumingMana, precondition))
		{
			yield return item;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Loyalty += UltimateCost;
		UltimateUsed = true;
		yield return SpellAnime;
		yield return HealAction(Value1);
		yield return BuffAction<Firepower>(Value2);
	}
}
