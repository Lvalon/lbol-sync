using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class EndShootAction : SimpleAction
{
	public Unit SourceUnit { get; }

	public EndShootAction(Unit source)
	{
		SourceUnit = source;
	}
}
