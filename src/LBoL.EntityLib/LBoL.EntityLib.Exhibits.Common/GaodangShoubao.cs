using System;
using JetBrains.Annotations;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3, ExpireStationLevel = 9, WeighterType = typeof(GaodangShoubaoWeighter))]
public sealed class GaodangShoubao : Exhibit
{
	private class GaodangShoubaoWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.CurrentStation.Level != 10) ? 1 : 0;
		}
	}
}
