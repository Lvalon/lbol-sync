using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;
using LBoL.EntityLib.StatusEffects.Marisa;
using LBoL.EntityLib.StatusEffects.Others;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Marisa;

public sealed class Potion : Card
{
	private sealed class PotionAchievementCounter : ICustomCounter
	{
		private int _counter;

		public CustomCounterResetTiming AutoResetTiming => CustomCounterResetTiming.PlayerActionStart;

		public void Increase(BattleController battle)
		{
			_counter++;
			if (_counter >= 8 && battle.GameRun.IsAutoSeed && battle.GameRun.JadeBoxes.Empty())
			{
				battle.GameRun.AchievementHandler.UnlockAchievement(AchievementKey.Potion);
			}
		}

		public void Reset(BattleController battle)
		{
			_counter = 0;
		}
	}

	protected override int AdditionalDamage
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return (Battle.Player?.GetStatusEffect<PotionBaseDamageSe>())?.Level ?? 0;
		}
	}

	public override IEnumerable<BattleAction> OnDraw()
	{
		return EnterHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (dstZone != CardZone.Hand)
		{
			return null;
		}
		return EnterHandReactor();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand)
		{
			React((LazySequencedReactor)AddToHandReactor);
		}
	}

	private IEnumerable<BattleAction> AddToHandReactor()
	{
		NotifyActivating();
		if (Battle.UpgradeTempCardsLevel > 0 && CanUpgradeAndPositive)
		{
			Upgrade();
		}
		List<DamageAction> list = new List<DamageAction>();
		foreach (BattleAction action in EnterHandReactor())
		{
			yield return action;
			if (action is DamageAction item)
			{
				list.Add(item);
			}
		}
		if (list.NotEmpty())
		{
			yield return new StatisticalTotalDamageAction(list);
		}
		Battle.IncreaseCounter<PotionAchievementCounter>();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		return EnterHandReactor(ensureInHand: false);
	}

	private IEnumerable<BattleAction> EnterHandReactor(bool ensureInHand = true)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (ensureInHand && Zone != CardZone.Hand)
		{
			Debug.LogWarning(Name + " is not in hand.");
			yield break;
		}
		yield return new GainManaAction(Mana);
		int num = 1;
		SplitPotionSe statusEffect = Battle.Player.GetStatusEffect<SplitPotionSe>();
		if (statusEffect != null)
		{
			num += statusEffect.Level;
		}
		EnemyUnit[] array = Battle.EnemyGroup.Alives.SampleManyOrAll(num, GameRun.BattleRng);
		EnemyUnit[] array2 = array;
		foreach (EnemyUnit target in array2)
		{
			if (target != null && target.IsAlive)
			{
				yield return AttackAction(target);
				PoisonPotionSe statusEffect2 = Battle.Player.GetStatusEffect<PoisonPotionSe>();
				if (statusEffect2 != null && target.IsAlive)
				{
					statusEffect2.NotifyActivating();
					yield return DebuffAction<Poison>(target, statusEffect2.Level, 0, 0, 0, startAutoDecreasing: true, 0.1f);
				}
				ColdPotionSe statusEffect3 = Battle.Player.GetStatusEffect<ColdPotionSe>();
				if (statusEffect3 != null && target.IsAlive)
				{
					statusEffect3.NotifyActivating();
					yield return DebuffAction<Cold>(target, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f);
				}
			}
		}
		yield return new ExileCardAction(this);
		ChargingPotionSe statusEffect4 = Battle.Player.GetStatusEffect<ChargingPotionSe>();
		if (statusEffect4 != null)
		{
			statusEffect4.NotifyActivating();
			yield return BuffAction<Charging>(statusEffect4.Level);
		}
		PotionDefenseSe statusEffect5 = Battle.Player.GetStatusEffect<PotionDefenseSe>();
		if (statusEffect5 != null)
		{
			statusEffect5.NotifyActivating();
			yield return DefenseAction(0, statusEffect5.Level, BlockShieldType.Direct, cast: false);
		}
		Battle.IncreaseCounter<PotionAchievementCounter>();
		yield return new SpecialResolveAction(this);
	}
}
