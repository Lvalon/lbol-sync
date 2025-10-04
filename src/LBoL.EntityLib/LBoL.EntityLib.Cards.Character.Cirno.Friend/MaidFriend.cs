using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno.Friend;

[UsedImplicitly]
public sealed class MaidFriend : Card
{
	protected override int AdditionalDamage => GetSeLevel<MaidFriendSe>();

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
			yield return PerformAction.Effect(Battle.Player, "MaidFairy");
			EnemyUnit target = Battle.EnemyGroup.Alives.MinBy((EnemyUnit unit) => unit.Hp);
			int val = Math.Max(0, AdditionalDamage / ConfigValue1);
			string gunName = "女仆妖精" + Math.Min(9, val);
			yield return AttackAction(target, Damage, gunName);
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			EnemyUnit target = Battle.EnemyGroup.Alives.MinBy((EnemyUnit unit) => unit.Hp);
			int val = Math.Max(0, AdditionalDamage / ConfigValue1);
			string gunName = "女仆妖精" + Math.Min(9, val) + "NoAni";
			yield return AttackAction(target, Damage, gunName);
			if (!Battle.BattleShouldEnd)
			{
				yield return new AddCardsToHandAction(Library.CreateCards<Knife>(Value2));
			}
			yield break;
		}
		Loyalty += UltimateCost;
		UltimateUsed = true;
		EnemyUnit target2 = Battle.EnemyGroup.Alives.MinBy((EnemyUnit unit) => unit.Hp);
		int val2 = Math.Max(0, AdditionalDamage / ConfigValue1);
		string gunName2 = "女仆妖精" + Math.Min(9, val2) + "NoAni";
		yield return AttackAction(target2, Damage, gunName2);
		if (!Battle.BattleShouldEnd)
		{
			yield return BuffAction<MaidFriendSe>(Value1);
		}
	}
}
