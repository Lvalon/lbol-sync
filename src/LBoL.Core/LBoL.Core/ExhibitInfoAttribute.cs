using System;
using System.Diagnostics.CodeAnalysis;

namespace LBoL.Core;

public class ExhibitInfoAttribute : Attribute
{
	internal sealed class ExpireWrappedExhibitWeighter : IExhibitWeighter
	{
		[MaybeNull]
		private readonly IExhibitWeighter _inner;

		private readonly int _stageLevel;

		private readonly int _stationLevel;

		public ExpireWrappedExhibitWeighter(IExhibitWeighter inner, int stageLevel, int stationLevel)
		{
			_inner = inner;
			_stageLevel = stageLevel;
			_stationLevel = stationLevel;
		}

		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.CurrentStage.Level > _stageLevel)
			{
				return 0f;
			}
			if (gameRun.CurrentStage.Level == _stageLevel && gameRun.CurrentStation.Level > _stationLevel)
			{
				return 0f;
			}
			return _inner?.WeightFor(type, gameRun) ?? 1f;
		}
	}

	public int ExpireStageLevel { get; set; } = int.MaxValue;

	public int ExpireStationLevel { get; set; } = int.MaxValue;

	public Type WeighterType { get; set; }

	internal IExhibitWeighter CreateWeighter()
	{
		if (ExpireStageLevel == int.MaxValue && ExpireStationLevel == int.MaxValue && WeighterType == null)
		{
			return null;
		}
		return new ExpireWrappedExhibitWeighter((WeighterType != null) ? ((IExhibitWeighter)Activator.CreateInstance(WeighterType)) : null, ExpireStageLevel, ExpireStationLevel);
	}
}
