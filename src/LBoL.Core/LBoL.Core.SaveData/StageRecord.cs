using System.Collections.Generic;
using System.Linq;

namespace LBoL.Core.SaveData;

public sealed class StageRecord
{
	public string Id;

	public List<StationRecord> Stations = new List<StationRecord>();

	public StageRecord Clone()
	{
		return new StageRecord
		{
			Id = Id,
			Stations = Stations.Select((StationRecord r) => r.Clone()).ToList()
		};
	}
}
