using System;
using JetBrains.Annotations;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Rare;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(GaodangShoubaoWeighter))]
public sealed class GaodangShoubao : Exhibit
{
	private class GaodangShoubaoWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.CurrentStation.Level == 10)
			{
				return 0f;
			}
			int level = gameRun.CurrentStage.Level;
			if (level > 3 || (level == 3 && gameRun.CurrentStation.Level > 9))
			{
				return 0f;
			}
			return 1f;
		}
	}
}
