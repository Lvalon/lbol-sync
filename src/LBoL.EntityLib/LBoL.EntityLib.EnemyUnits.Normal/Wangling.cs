using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class Wangling : EnemyUnit
{
	private EnemyUnit _grazeTarget;

	public override void OnSpawn(EnemyUnit spawner)
	{
		if (spawner is Yuyuko grazeTarget)
		{
			_grazeTarget = grazeTarget;
		}
		React(PerformAction.Sfx("GhostSpawn"));
	}

	private IEnumerable<BattleAction> Graze()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		EnemyUnit target = _grazeTarget ?? this;
		int? level = 2;
		bool startAutoDecreasing = _grazeTarget.RootIndex <= RootIndex;
		yield return new ApplyStatusEffectAction<Graze>(target, level, null, null, null, 0f, startAutoDecreasing);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		if ((TurnCounter + RootIndex) % 3 == 0)
		{
			yield return new SimpleEnemyMove(Intention.Graze(), Graze());
			yield break;
		}
		yield return AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, Damage2));
		if (TurnCounter > 1)
		{
			yield return NegativeMove(null, typeof(YuyukoDeath), 1);
		}
	}
}
