using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Marisa;
using LBoL.EntityLib.StatusEffects.Neutral.Blue;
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
			if (_counter >= 8 && battle.GameRun.IsAutoSeed && battle.GameRun.JadeBox.Empty())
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

	private IEnumerable<BattleAction> EnterHandReactor()
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (Zone != CardZone.Hand)
		{
			Debug.LogWarning(Name + " is not in hand.");
			yield break;
		}
		yield return new GainManaAction(Mana);
		EnemyUnit target = Battle.EnemyGroup.Where((EnemyUnit u) => u.IsAlive).Sample(GameRun.BattleRng);
		if (target != null && target.IsAlive)
		{
			yield return AttackAction(target);
			PoisonPotionSe statusEffect = Battle.Player.GetStatusEffect<PoisonPotionSe>();
			if (statusEffect != null && target.IsAlive)
			{
				statusEffect.NotifyActivating();
				yield return DebuffAction<Poison>(target, statusEffect.Level);
			}
			ChillPotionSe statusEffect2 = Battle.Player.GetStatusEffect<ChillPotionSe>();
			if (statusEffect2 != null && target.IsAlive)
			{
				statusEffect2.NotifyActivating();
				yield return DebuffAction<ChillSe>(target, statusEffect2.Level);
			}
		}
		yield return new ExileCardAction(this);
		ChargingPotionSe statusEffect3 = Battle.Player.GetStatusEffect<ChargingPotionSe>();
		if (statusEffect3 != null)
		{
			statusEffect3.NotifyActivating();
			yield return BuffAction<Charging>(statusEffect3.Level);
		}
		PotionDefenseSe statusEffect4 = Battle.Player.GetStatusEffect<PotionDefenseSe>();
		if (statusEffect4 != null)
		{
			statusEffect4.NotifyActivating();
			yield return DefenseAction(0, statusEffect4.Level, BlockShieldType.Direct, cast: false);
		}
		Battle.IncreaseCounter<PotionAchievementCounter>();
	}
}
