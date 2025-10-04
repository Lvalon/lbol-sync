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
public sealed class LilyFriend : Card
{
	[UsedImplicitly]
	public ManaGroup TurnMana => Mana;

	[UsedImplicitly]
	public ManaGroup ActiveMana
	{
		get
		{
			if (!IsUpgraded)
			{
				return ManaGroup.Blues(1) + ManaGroup.Greens(2);
			}
			return ManaGroup.Philosophies(1) + ManaGroup.Greens(2);
		}
	}

	[UsedImplicitly]
	public int Heal
	{
		get
		{
			if (!IsUpgraded)
			{
				return 6;
			}
			return 8;
		}
	}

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
				yield break;
			}
			yield return PerformAction.Sfx("FairySupport");
			yield return PerformAction.Effect(Battle.Player, "LilyFairy");
			yield return new GainManaAction(Mana);
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> SummonActions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackRandomAliveEnemyAction(gunPair);
		}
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
			yield return new GainManaAction(ActiveMana);
		}
		else
		{
			Loyalty += UltimateCost;
			UltimateUsed = true;
			yield return SkillAnime;
			yield return HealAction(Heal);
		}
	}
}
