using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Cirno.Friend;

[UsedImplicitly]
public sealed class SunnyFriend : Card
{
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
		int i = 0;
		while (true)
		{
			if (i < Battle.FriendPassiveTimes)
			{
				if (Battle.BattleShouldEnd)
				{
					break;
				}
				yield return PerformAction.Sfx("FairySupport");
				yield return PerformAction.Effect(Battle.Player, "SunnyFairy");
				CardGuns = new Guns("SunnyPasNoAni", Value1);
				foreach (GunPair gunPair in CardGuns.GunPairs)
				{
					yield return AttackRandomAliveEnemyAction(gunPair);
				}
				i++;
				continue;
			}
			yield return new SpecialResolveAction(this);
			break;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return SkillAnime;
			yield return BuffAction<GuangxueMicai>(0, Light);
			yield break;
		}
		Loyalty += UltimateCost;
		UltimateUsed = true;
		CardGuns = new Guns("SunnyPas", Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackRandomAliveEnemyAction(gunPair);
		}
		if (!Battle.BattleShouldEnd)
		{
			yield return BuffAction<Firepower>(Value2);
		}
	}
}
