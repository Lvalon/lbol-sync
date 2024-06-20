using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceLance : Card
{
	protected override int AdditionalValue1
	{
		get
		{
			if (Battle == null || !Battle.Player.HasStatusEffect<ColdHeartedSe>())
			{
				return 0;
			}
			return 1;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageDealing, OnPlayerDamageDealing, GameEventPriority.ConfigDefault);
	}

	private void OnPlayerDamageDealing(DamageDealingEventArgs args)
	{
		if (args.ActionSource == this && args.Targets != null && args.Targets.Any((Unit target) => target.HasStatusEffect<Cold>()))
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(Value1);
			args.AddModifier(this);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		string gunName = GunName;
		if (Battle.Player.HasStatusEffect<ColdHeartedSe>())
		{
			gunName = "血脉" + GunName;
		}
		yield return AttackAction(selector, gunName);
	}
}
