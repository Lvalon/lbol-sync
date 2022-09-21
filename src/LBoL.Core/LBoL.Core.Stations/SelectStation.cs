using LBoL.Core.SaveData;
using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public sealed class SelectStation : Station
{
	public override StationType Type => StationType.Select;

	public EnemyUnit[] Opponents { get; private set; }

	protected internal override void OnEnter()
	{
		Opponents = GameRun.GetOpponentCandidates();
	}

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = Type
		};
	}
}
