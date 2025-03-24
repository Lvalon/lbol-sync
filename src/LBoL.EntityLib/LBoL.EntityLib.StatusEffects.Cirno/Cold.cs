using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class Cold : StatusEffect
{
	[UsedImplicitly]
	public int StackDamage => BaseDamage * StackMultiply;

	[UsedImplicitly]
	public int StackMultiply => GetSeLevel<ColdUp>() + 2;

	[UsedImplicitly]
	public int BaseDamage => 9;

	public static bool CanPlayEffect { get; set; }

	public int Times { get; private set; }

	public override string UnitEffectName => "ColdLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.AllEnemyTurnStarting, (GameEventArgs _) =>
		{
			CanPlayEffect = true;
		});
		ReactOwnerEvent(Battle.AllEnemyTurnStarted, OnAllEnemyTurnStarted);
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		React(PerformAction.Animation(unit, "hit", 0.3f));
		Times = 1;
	}

	private IEnumerable<BattleAction> OnAllEnemyTurnStarted(GameEventArgs args)
	{
		if (Owner != null && !Battle.BattleShouldEnd)
		{
			if (CanPlayEffect)
			{
				CanPlayEffect = false;
				yield return PerformAction.Effect(Battle.Player, "ColdLaunch");
			}
			yield return DamageAction.LoseLife(Owner, BaseDamage, "Cold1");
			yield return new RemoveStatusEffectAction(this);
		}
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (Owner != null && !Battle.BattleShouldEnd && Owner.IsExtraTurn)
		{
			yield return PerformAction.Effect(Battle.Player, "ColdLaunch");
			yield return DamageAction.LoseLife(Owner, BaseDamage, "Cold1");
			yield return new RemoveStatusEffectAction(this);
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool flag = base.Stack(other);
		if (flag)
		{
			int times = Times + 1;
			Times = times;
			if (GameRun.IsAutoSeed && GameRun.JadeBoxes.Empty() && Times == 9)
			{
				GameRun.AchievementHandler.UnlockAchievement(AchievementKey.Cold);
			}
			React(DamageAction.LoseLife(Owner, StackDamage, "Cold2"));
		}
		return flag;
	}
}
