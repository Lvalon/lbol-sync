using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Shining;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class Knife : Card
{
	private sealed class KnifeAchievementCounter : ICustomCounter
	{
		private int _counter;

		public CustomCounterResetTiming AutoResetTiming => CustomCounterResetTiming.PlayerTurnStart;

		public void Increase(BattleController battle)
		{
			_counter++;
			if (_counter >= 10 && battle.GameRun.IsAutoSeed && battle.GameRun.JadeBoxes.Empty())
			{
				battle.GameRun.AchievementHandler.UnlockAchievement(AchievementKey.Knife);
			}
		}

		public void Reset(BattleController battle)
		{
			_counter = 0;
		}
	}

	public override bool IsForceCost
	{
		get
		{
			if (Battle != null && Battle.Player.HasExhibit<SakuyaW>())
			{
				return Battle.Player.GetExhibit<SakuyaW>().Active;
			}
			return false;
		}
	}

	[UsedImplicitly]
	public DamageInfo DropDamage => DamageInfo.Attack(Value1);

	public override bool OnDiscardVisual => false;

	public override bool OnExileVisual => false;

	public override bool OnMoveVisual => false;

	protected override int AdditionalValue2
	{
		get
		{
			if (Battle == null || !Battle.Player.HasStatusEffect<KnifeWithLockedOn>())
			{
				return 0;
			}
			return Battle.Player.GetStatusEffect<KnifeWithLockedOn>().Level;
		}
	}

	protected override string GetBaseDescription()
	{
		if (Value2 <= 0)
		{
			return base.GetBaseDescription();
		}
		return GetExtraDescription1;
	}

	public override IEnumerable<BattleAction> OnDiscard(CardZone srcZone)
	{
		if (Battle.BattleShouldEnd || srcZone != CardZone.Hand)
		{
			return null;
		}
		return LeaveHandReactor();
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (Battle.BattleShouldEnd || srcZone != CardZone.Hand)
		{
			return null;
		}
		return LeaveHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (Battle.BattleShouldEnd || srcZone != CardZone.Hand || dstZone == CardZone.Hand)
		{
			return null;
		}
		return LeaveHandReactor();
	}

	private IEnumerable<BattleAction> LeaveHandReactor()
	{
		EnemyUnit target = Battle.EnemyGroup.Alives.FirstOrDefault((EnemyUnit enemy) => enemy.HasStatusEffect<KnifeTarget>()) ?? Battle.EnemyGroup.Alives.MinBy((EnemyUnit unit) => unit.Hp);
		yield return AttackAction(target, DropDamage, IsUpgraded ? "TSakuyaKnifeAutoB" : "TSakuyaKnifeAuto");
		if (Battle.Player.HasStatusEffect<DangerousMagicianSe>())
		{
			int level = Battle.Player.GetStatusEffect<DangerousMagicianSe>().Level;
			yield return BuffAction<TimeAuraSe>(level, 0, 0, 0, 0f);
		}
		Battle.IncreaseCounter<KnifeAchievementCounter>();
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (Value2 > 0)
		{
			EnemyUnit selectedEnemy = selector.SelectedEnemy;
			if (selectedEnemy.IsAlive)
			{
				yield return DebuffAction<LockedOn>(selectedEnemy, Value2);
			}
		}
		if (!Battle.BattleShouldEnd)
		{
			if (Battle.Player.HasStatusEffect<DangerousMagicianSe>())
			{
				int level = Battle.Player.GetStatusEffect<DangerousMagicianSe>().Level;
				yield return BuffAction<TimeAuraSe>(level, 0, 0, 0, 0f);
			}
			Battle.IncreaseCounter<KnifeAchievementCounter>();
		}
	}
}
