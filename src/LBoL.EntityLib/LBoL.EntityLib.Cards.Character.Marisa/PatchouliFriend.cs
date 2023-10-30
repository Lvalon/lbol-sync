using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class PatchouliFriend : Card
{
	[UsedImplicitly]
	public override FriendCostInfo FriendU => new FriendCostInfo(UltimateCost, FriendCostType.Active);

	[UsedImplicitly]
	public int Power
	{
		get
		{
			if (!IsUpgraded)
			{
				return 5;
			}
			return 6;
		}
	}

	[UsedImplicitly]
	public int PassiveColor => PassiveCost;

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
			yield return ConvertManaAction.PhilosophyRandomMana(Battle.BattleMana, PassiveColor, GameRun.BattleRng);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return SkillAnime;
			yield return BuffAction<Firepower>(Value1);
			yield return BuffAction<Spirit>(Value1);
			yield return new GainPowerAction(Power);
		}
		else
		{
			Loyalty += UltimateCost;
			yield return SkillAnime;
			yield return new AddCardsToHandAction(Library.CreateCards<Potion>(Value2));
		}
	}
}
