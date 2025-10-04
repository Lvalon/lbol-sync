using System.Collections.Generic;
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
public sealed class StarFriend : Card
{
	public static string PassiveGunName = "StarPasNoAni";

	[UsedImplicitly]
	public int Light => 1;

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
			yield return PerformAction.Effect(Battle.Player, "StarFairy");
			yield return AttackAction(Battle.AllAliveEnemies, PassiveGunName);
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			CardGuns = new Guns(GunName, Value1);
			foreach (GunPair gunPair in CardGuns.GunPairs)
			{
				yield return AttackAllAliveEnemyAction(gunPair);
			}
			yield break;
		}
		Loyalty += UltimateCost;
		UltimateUsed = true;
		yield return BuffAction<StarFriendSe>(Light);
		CardGuns = new Guns("StarPas", Value2);
		foreach (GunPair gunPair2 in CardGuns.GunPairs)
		{
			yield return AttackAllAliveEnemyAction(gunPair2);
		}
	}
}
