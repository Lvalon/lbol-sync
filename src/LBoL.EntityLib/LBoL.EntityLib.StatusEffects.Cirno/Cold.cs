using System.Collections.Generic;
using JetBrains.Annotations;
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

	public override string UnitEffectName => "ColdLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.EnemyRoundStarting, (GameEventArgs _) =>
		{
			CanPlayEffect = true;
		});
		ReactOwnerEvent(Battle.EnemyRoundStarted, OnEnemyRoundStarted);
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		React(PerformAction.Animation(unit, "hit", 0.3f));
	}

	private IEnumerable<BattleAction> OnEnemyRoundStarted(GameEventArgs args)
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
		React(DamageAction.LoseLife(Owner, StackDamage, "Cold2"));
		return base.Stack(other);
	}
}
