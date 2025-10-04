using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.Cards.Character.Cirno.Friend;

[UsedImplicitly]
public sealed class LarvaFriend : Card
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
			yield return PerformAction.Effect(Battle.Player, "LarvaFairy");
			yield return DebuffAction<Poison>(Battle.RandomAliveEnemy, Value1);
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return SkillAnime;
			yield return UpgradeAllHandsAction();
			yield break;
		}
		Loyalty += UltimateCost;
		UltimateUsed = true;
		yield return PerformAction.Gun(Battle.Player, Battle.AllAliveEnemies.FirstOrDefault(), "LarvaUlt", 1f);
		foreach (BattleAction item in DebuffAction<Poison>(Battle.AllAliveEnemies, Value2))
		{
			yield return item;
		}
		foreach (EnemyUnit item2 in Battle.AllAliveEnemies.Where((EnemyUnit enemy) => enemy.HasStatusEffect<Poison>()))
		{
			if (Battle.BattleShouldEnd)
			{
				yield break;
			}
			foreach (BattleAction item3 in item2.GetStatusEffect<Poison>().TakeEffect())
			{
				yield return item3;
			}
		}
	}
}
