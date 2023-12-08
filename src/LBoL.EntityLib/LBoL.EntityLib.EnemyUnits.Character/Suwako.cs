using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Suwako : EnemyUnit
{
	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return AttackMove(GetMove(0), "EKoishiShoot2", Damage1, 2);
	}
}
