using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public class SelectStation : Station
{
	public override StationType Type => StationType.Select;

	public EnemyUnit[] Opponents { get; private set; }

	protected internal override void OnEnter()
	{
		Opponents = GameRun.GetOpponentCandidates();
	}
}
