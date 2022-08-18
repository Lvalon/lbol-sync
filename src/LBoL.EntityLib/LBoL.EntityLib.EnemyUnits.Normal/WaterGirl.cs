using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class WaterGirl : EnemyUnit
{
	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return AttackMove(GetMove(0), Gun1, Damage1);
	}
}
