using System.Collections.Generic;
using LBoL.Core.Battle;

namespace LBoL.Core.Units;

public interface IEnemyMove
{
	Intention Intention { get; }

	IEnumerable<BattleAction> Actions { get; }
}
