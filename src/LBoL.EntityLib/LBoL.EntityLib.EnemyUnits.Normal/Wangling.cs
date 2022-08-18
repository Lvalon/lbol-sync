using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;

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
		yield return new ApplyStatusEffectAction<Graze>(_grazeTarget ?? this, Count1);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		if ((TurnCounter + RootIndex) % 3 == 0)
		{
			yield return new SimpleEnemyMove(Intention.Defend(), Graze());
		}
		else
		{
			yield return AttackMove(GetMove(0), Gun1, Damage1);
		}
	}
}
